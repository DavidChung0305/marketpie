using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 前台公開的市集：不用登入，只回公開欄位
    public class MarketPublicService
    {
        private readonly MarketpiedbContext _context;
        private readonly BrandService _brandService;

        public MarketPublicService(MarketpiedbContext context, BrandService brandService)
        {
            _context = context;
            _brandService = brandService;
        }

        // 公開的市集：已上架（Status 1）、審核通過（ReviewStatus 3），而且還沒結束
        // 即使背景服務尚未更新過期狀態，也透過 EndDate 排除已結束的市集
        private IQueryable<Market> PublicMarkets()
        {
            DateTime today = TaiwanTime.Today;
            return CompleteMarkets().Where(m => m.Status == 1 && m.EndDate >= today);
        }

        // 審核通過、公開需要的欄位都有值（草稿允許空值）
        private IQueryable<Market> CompleteMarkets()
        {
            return _context.Markets.Where(m =>
                m.ReviewStatus == 3
                && m.StartDate != null
                && m.EndDate != null
                && m.ApplicationStartDate != null
                && m.ApplicationEndDate != null
                && m.BoothLimit != null);
        }

        // 市集詳情；已結束的也能看（列表不顯示，但舊連結和品牌頁的出攤紀錄會連過來）
        // Markets.Status：1 已上架、3 已過期可以看；0 未上架、2 已下架、4 強制下架回 null
        // 261025改為：公開市集詳情：與探索列表使用相同的公開條件
        // 261025改為：僅審核通過、已上架且活動尚未結束的市集可以查看
        public async Task<MarketPublicDetailDTO?> GetMarketAsync(int marketId)
        {
            Market? m = await PublicMarkets()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MarketId == marketId );
            if (m == null)
                return null;

            Organizer organizer = await _context.Organizers.AsNoTracking()
                .FirstAsync(o => o.OrganizerId == m.OrganizerId);

            List<string> photos = await _context.MarketImages
                .Where(i => i.MarketId == marketId)
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToListAsync();

            var schedules = await _context.MarketSchedules
                .Where(s => s.MarketId == marketId)
                .OrderBy(s => s.ScheduleDate)
                .ToListAsync();

            List<MarketCategoryDTO> categories = await (
                from mc in _context.MarketCategories
                join c in _context.Categories on mc.CategoryId equals c.CategoryId
                where mc.MarketId == marketId
                orderby c.CategoryId
                select new MarketCategoryDTO { CategoryId = c.CategoryId, Name = c.CategoryName })
                .ToListAsync();

            int approvedCount = (await ApprovedCountsAsync(new List<int> { marketId }))
                .GetValueOrDefault(marketId);
            bool ended = m.Status == 3 || m.EndDate!.Value.Date < TaiwanTime.Today;

            return new MarketPublicDetailDTO
            {
                Id = m.MarketId,
                Name = m.MarketName,
                Description = m.Description,
                PosterUrl = string.IsNullOrWhiteSpace(m.PosterUrl) ? null : m.PosterUrl,
                Photos = photos,
                State = ended ? "ended" : "open",
                StartDate = m.StartDate!.Value,
                EndDate = m.EndDate!.Value,
                Schedules = schedules.Select(s => new MarketScheduleDTO
                {
                    Date = s.ScheduleDate.ToDateTime(TimeOnly.MinValue),
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm")
                }).ToList(),
                City = m.City,
                District = m.District,
                Address = m.Address,
                Categories = categories,
                Organizer = new MarketOrganizerDTO
                {
                    OrganizerId = organizer.OrganizerId,
                    Name = organizer.OrganizerName,
                    LogoUrl = organizer.LogoImage,
                    Website = organizer.OrganizerWeb,
                    ContactEmail = m.ContactEmail
                },
                Recruitment = new MarketRecruitmentDTO
                {
                    Status = ended ? "closed" : GetRecruitmentStatus(m, approvedCount, TaiwanTime.Now),
                    ApplicationStartDate = m.ApplicationStartDate!.Value,
                    ApplicationEndDate = m.ApplicationEndDate!.Value,
                    BoothFee = (int)(m.BoothFee ?? 0),
                    BoothLimit = m.BoothLimit!.Value,
                    RemainingBooths = Math.Max(0, m.BoothLimit.Value - approvedCount),
                    BoothWidth = m.BoothWidth,
                    BoothDepth = m.BoothDepth,
                    Requirements = m.RecruitmentRequirements,
                    BoothLayoutUrl = m.BoothLayoutUrl
                },
                Brands = await _brandService.GetMarketBrandsAsync(marketId)
            };
        }

        // 市集列表：先在資料庫篩選、排序與分頁，再查這一頁的圖片、分類與報名數
        public async Task<MarketListDTO> GetMarketsAsync(MarketQueryDTO query)
        {
            IQueryable<Market> markets = PublicMarkets();

            string keyword = query.Keyword?.Trim() ?? "";
            if (keyword != "")
            {
                markets = markets.Where(m =>
                    m.MarketName.Contains(keyword)
                    || m.Description!.Contains(keyword)
                    || m.Address!.Contains(keyword)
                    || _context.Organizers.Any(o => o.OrganizerId == m.OrganizerId && o.OrganizerName.Contains(keyword))
                    || (from mc in _context.MarketCategories
                        join c in _context.Categories on mc.CategoryId equals c.CategoryId
                        where mc.MarketId == m.MarketId && c.CategoryName.Contains(keyword)
                        select mc).Any());
            }

            // 資料庫同時有「台北市」和「臺北市」，比對前統一成「臺」
            string city = NormalizeCity(query.City);
            if (city != "")
                markets = markets.Where(m => m.City!.Replace("台", "臺") == city);

            string categoryGroup = query.CategoryGroup?.Trim() ?? "";
            if (categoryGroup != "")
            {
                markets = markets.Where(m =>
                    (from mc in _context.MarketCategories
                     join c in _context.Categories on mc.CategoryId equals c.CategoryId
                     where mc.MarketId == m.MarketId && c.CategoryGroup == categoryGroup
                     select mc).Any());
            }

            if (query.DateFrom != null)
            {
                DateTime from = query.DateFrom.Value.Date;
                markets = markets.Where(m => m.EndDate >= from);
            }
            if (query.DateTo != null)
            {
                DateTime toExclusive = query.DateTo.Value.Date.AddDays(1);
                markets = markets.Where(m => m.StartDate < toExclusive);
            }

            int totalCount = await markets.CountAsync();

            IOrderedQueryable<Market> sorted = query.Sort switch
            {
                "name" => markets.OrderBy(m => m.MarketName),
                // 審核通過的時間當作上架時間
                "newest" => markets.OrderByDescending(m => m.ReviewedTime ?? m.CreatedTime),
                _ => markets.OrderBy(m => m.StartDate)
            };

            List<Market> page = await sorted
                .ThenBy(m => m.MarketId)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return new MarketListDTO
            {
                Items = await ToListItemsAsync(page),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        // 可以收藏的市集：和列表一樣是公開、還沒結束的
        public async Task<bool> IsListedAsync(int marketId)
        {
            return await PublicMarkets().AnyAsync(m => m.MarketId == marketId);
        }

        // 收藏頁：依 ID 查市集（含已結束、已下架），草稿與未審核通過的不回
        public async Task<List<Market>> GetCompleteMarketsAsync(List<int> marketIds)
        {
            return await CompleteMarkets()
                .Where(m => marketIds.Contains(m.MarketId))
                .AsNoTracking()
                .ToListAsync();
        }

        // 列表卡片：一次查這些市集的主辦方、分類、圖片與報名數（列表和收藏頁共用）
        public async Task<List<MarketListItemDTO>> ToListItemsAsync(List<Market> page)
        {
            List<int> marketIds = page.Select(m => m.MarketId).ToList();
            List<int> organizerIds = page.Select(m => m.OrganizerId).Distinct().ToList();

            Dictionary<int, string> organizerNames = await _context.Organizers
                .Where(o => organizerIds.Contains(o.OrganizerId))
                .ToDictionaryAsync(o => o.OrganizerId, o => o.OrganizerName);

            var categories = await (
                from mc in _context.MarketCategories
                join c in _context.Categories on mc.CategoryId equals c.CategoryId
                where marketIds.Contains(mc.MarketId)
                orderby c.CategoryId
                select new { mc.MarketId, c.CategoryName, c.CategoryGroup }).ToListAsync();

            var photos = await _context.MarketImages
                .Where(i => marketIds.Contains(i.MarketId))
                .GroupBy(i => i.MarketId)
                .Select(g => new
                {
                    MarketId = g.Key,
                    Url = g.OrderBy(i => i.SortOrder).Select(i => i.ImageUrl).First()
                })
                .ToDictionaryAsync(x => x.MarketId, x => x.Url);

            Dictionary<int, int> approvedCounts = await ApprovedCountsAsync(marketIds);

            DateTime now = TaiwanTime.Now;
            List<MarketListItemDTO> items = page.Select(m => new MarketListItemDTO
            {
                Id = m.MarketId,
                Name = m.MarketName,
                CoverUrl = !string.IsNullOrWhiteSpace(m.PosterUrl) ? m.PosterUrl : photos.GetValueOrDefault(m.MarketId),
                StartDate = m.StartDate!.Value,
                EndDate = m.EndDate!.Value,
                City = m.City,
                District = m.District,
                Address = m.Address,
                OrganizerName = organizerNames.GetValueOrDefault(m.OrganizerId, ""),
                CategoryGroups = categories
                    .Where(c => c.MarketId == m.MarketId && c.CategoryGroup != null)
                    .Select(c => c.CategoryGroup!)
                    .Distinct()
                    .ToList(),
                Categories = categories.Where(c => c.MarketId == m.MarketId).Select(c => c.CategoryName).ToList(),
                BoothFee = (int)(m.BoothFee ?? 0),
                RecruitmentStatus = GetRecruitmentStatus(m, approvedCounts.GetValueOrDefault(m.MarketId), now)
            }).ToList();

            return items;
        }

        // 招募狀態；報名期間是開始日 00:00 起，到截止日當天結束（和 VendorApplicationService 報名檢查相同）
        // 之後的公開市集詳情 GET /api/markets/{id} 也用這個方法，避免列表和詳情顯示不一致
        public static string GetRecruitmentStatus(Market market, int approvedCount, DateTime now)
        {
            if (now < market.ApplicationStartDate!.Value.Date)
                return "upcoming";
            if (now >= market.ApplicationEndDate!.Value.Date.AddDays(1))
                return "closed";
            if (approvedCount >= market.BoothLimit)
                return "full";
            return "open";
        }

        // 每場市集占用名額的報名數（審核通過且沒有退款，見 VendorApplicationService.OccupyingBooths）
        private async Task<Dictionary<int, int>> ApprovedCountsAsync(List<int> marketIds)
        {
            return await VendorApplicationService.OccupyingBooths(_context)
                .Where(a => marketIds.Contains(a.MarketId))
                .GroupBy(a => a.MarketId)
                .Select(g => new { MarketId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.MarketId, x => x.Count);
        }

        private static string NormalizeCity(string? city)
        {
            return (city?.Trim() ?? "").Replace("台", "臺");
        }
    }
}
