using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 前台「特色品牌」：攤位資料完整的攤商自動公開，攤商不能選擇隱藏
    // 只回公開欄位，不含負責人、電話、Email、商品價格
    public class BrandService
    {
        private readonly MarketpiedbContext _context;

        public BrandService(MarketpiedbContext context)
        {
            _context = context;
        }

        // 公開的攤商：帳號正常，且攤位資料完整
        // 完整的條件和報名時檢查的相同（VendorApplicationService.GetStallMissingAsync）
        private IQueryable<Vendor> PublicVendors()
        {
            return _context.Vendors.Where(v =>
                _context.Accounts.Any(a => a.AccountId == v.AccountId && a.Status == (int)CEnums.AccountStatus.正常)
                && !string.IsNullOrWhiteSpace(v.VendorName)
                && !string.IsNullOrWhiteSpace(v.ContactName)
                && !string.IsNullOrWhiteSpace(v.ContactPhone)
                && !string.IsNullOrWhiteSpace(v.Description)
                && !string.IsNullOrWhiteSpace(v.LogoImage)
                && _context.VendorCategories.Any(c => c.VendorId == v.VendorId)
                && _context.VendorImages.Count(i => i.VendorId == v.VendorId) >= 3
                && _context.VendorProducts.Any(p => p.VendorId == v.VendorId));
        }

        // 品牌列表；品牌數量不多，先篩出符合條件的品牌，再在記憶體排序與分頁
        public async Task<BrandListDTO> GetBrandsAsync(BrandQueryDTO query)
        {
            IQueryable<Vendor> vendors = PublicVendors();

            string keyword = query.Keyword?.Trim() ?? "";
            if (keyword != "")
            {
                vendors = vendors.Where(v =>
                    v.VendorName.Contains(keyword)
                    || v.Description!.Contains(keyword)
                    || (from vc in _context.VendorCategories
                        join c in _context.Categories on vc.CategoryId equals c.CategoryId
                        where vc.VendorId == v.VendorId && c.CategoryName.Contains(keyword)
                        select vc).Any());
            }

            string categoryGroup = query.CategoryGroup?.Trim() ?? "";
            if (categoryGroup != "")
            {
                vendors = vendors.Where(v =>
                    (from vc in _context.VendorCategories
                     join c in _context.Categories on vc.CategoryId equals c.CategoryId
                     where vc.VendorId == v.VendorId && c.CategoryGroup == categoryGroup
                     select vc).Any());
            }

            List<BrandListItemDTO> items = await ToListItemsAsync(vendors);

            Dictionary<int, DateTime> createdTimes = query.Sort == "newest"
                ? await vendors.ToDictionaryAsync(v => v.VendorId, v => v.CreatedTime)
                : new();
            IEnumerable<BrandListItemDTO> sorted = query.Sort switch
            {
                "name" => items.OrderBy(b => b.Brand, StringComparer.Create(new System.Globalization.CultureInfo("zh-TW"), false)),
                "newest" => items.OrderByDescending(b => createdTimes[b.StallId]),
                // upcoming：有下一場的排前面，依出攤日期由近到遠
                _ => items.OrderBy(b => b.NextMarket == null)
                    .ThenBy(b => b.NextMarket?.StartDate)
                    .ThenBy(b => b.StallId)
            };

            return new BrandListDTO
            {
                Items = sorted.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = items.Count
            };
        }

        // 會員追蹤的品牌（我的收藏），最近追蹤的在前；品牌資料變不完整（未公開）就不列出
        public async Task<List<BrandListItemDTO>> GetFollowedBrandsAsync(int memberId)
        {
            Dictionary<int, DateTime> followedTimes = await _context.MemberBrandFollows
                .Where(f => f.MemberId == memberId)
                .ToDictionaryAsync(f => f.VendorId, f => f.CreatedTime);
            List<int> vendorIds = followedTimes.Keys.ToList();

            List<BrandListItemDTO> items = await ToListItemsAsync(
                PublicVendors().Where(v => vendorIds.Contains(v.VendorId)));
            return items.OrderByDescending(b => followedTimes[b.StallId]).ToList();
        }

        // 品牌卡片資料（品牌列表、我追蹤的品牌共用）：分類、封面照片、下一場出攤
        private async Task<List<BrandListItemDTO>> ToListItemsAsync(IQueryable<Vendor> vendors)
        {
            var rows = await vendors
                .Select(v => new
                {
                    v.VendorId,
                    v.VendorName,
                    v.LogoImage,
                    v.Description
                })
                .ToListAsync();
            List<int> vendorIds = rows.Select(r => r.VendorId).ToList();

            var categories = await (
                from vc in _context.VendorCategories
                join c in _context.Categories on vc.CategoryId equals c.CategoryId
                where vendorIds.Contains(vc.VendorId)
                orderby vc.CategoryId
                select new { vc.VendorId, c.CategoryName, c.CategoryGroup }).ToListAsync();

            var covers = await _context.VendorImages
                .Where(i => vendorIds.Contains(i.VendorId))
                .GroupBy(i => i.VendorId)
                .Select(g => new
                {
                    VendorId = g.Key,
                    Url = g.OrderBy(i => i.SortOrder).Select(i => i.ImageUrl).First()
                })
                .ToListAsync();

            // 每個品牌最近的一場即將出攤
            List<BrandMarketRow> upcoming = await AppearancesQuery(vendorIds)
                .Where(UpcomingOnly)
                .ToListAsync();
            Dictionary<int, BrandMarketRow> nextByVendor = upcoming
                .GroupBy(m => m.VendorId)
                .ToDictionary(g => g.Key, g => g.OrderBy(m => m.StartDate).First());

            return rows.Select(r =>
            {
                nextByVendor.TryGetValue(r.VendorId, out BrandMarketRow? next);
                return new BrandListItemDTO
                {
                    StallId = r.VendorId,
                    Brand = r.VendorName,
                    Logo = r.LogoImage,
                    CoverPhoto = covers.FirstOrDefault(c => c.VendorId == r.VendorId)?.Url,
                    Summary = ToSummary(r.Description),
                    Categories = categories.Where(c => c.VendorId == r.VendorId).Select(c => c.CategoryName).ToList(),
                    CategoryGroup = categories.FirstOrDefault(c => c.VendorId == r.VendorId)?.CategoryGroup,
                    NextMarket = next == null ? null : new BrandNextMarketDTO
                    {
                        MarketId = next.MarketId,
                        Name = next.Name,
                        StartDate = next.StartDate,
                        City = next.City
                    }
                };
            }).ToList();
        }

        // 品牌有沒有公開（攤位資料完整）；行事曆、公告、追蹤都只對公開的品牌開放
        public Task<bool> IsPublicAsync(int stallId)
        {
            return PublicVendors().AnyAsync(v => v.VendorId == stallId);
        }

        // 品牌詳情；找不到或資料不完整（未公開）回 null
        // memberId：一般會員登入時傳入，用來判斷是否已追蹤
        public async Task<BrandDetailDTO?> GetBrandAsync(int stallId, int? memberId = null)
        {
            Vendor? vendor = await PublicVendors().FirstOrDefaultAsync(v => v.VendorId == stallId);
            if (vendor == null)
                return null;

            BrandDetailDTO dto = new BrandDetailDTO
            {
                StallId = vendor.VendorId,
                Brand = vendor.VendorName,
                Logo = vendor.LogoImage,
                Description = vendor.Description,
                FollowerCount = await _context.MemberBrandFollows.CountAsync(f => f.VendorId == stallId),
                IsFollowing = memberId != null
                    && await _context.MemberBrandFollows.AnyAsync(f => f.VendorId == stallId && f.MemberId == memberId)
            };
            dto.Photos = await _context.VendorImages
                .Where(i => i.VendorId == stallId)
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToListAsync();
            dto.Categories = await (
                from vc in _context.VendorCategories
                join c in _context.Categories on vc.CategoryId equals c.CategoryId
                where vc.VendorId == stallId
                orderby vc.CategoryId
                select new BrandCategoryDTO
                {
                    CategoryId = c.CategoryId,
                    Name = c.CategoryName,
                    CategoryGroup = c.CategoryGroup
                }).ToListAsync();
            // 品牌頁不顯示價格，DTO 不含 UnitPrice
            dto.Products = await _context.VendorProducts
                .Where(p => p.VendorId == stallId)
                .OrderBy(p => p.ProductId)
                .Select(p => new BrandProductDTO
                {
                    ProductId = p.ProductId,
                    Name = p.ProductName,
                    Description = p.ProductDescription,
                    Picture = p.ProductPicture
                })
                .ToListAsync();

            List<BrandMarketRow> markets = await AppearancesQuery(new List<int> { stallId }).ToListAsync();
            Func<BrandMarketRow, bool> isUpcoming = UpcomingOnly.Compile();
            dto.UpcomingMarkets = markets
                .Where(isUpcoming)
                .OrderBy(m => m.StartDate)
                .Select(m => ToMarketDTO(m, m.BoothNumber))
                .ToList();
            dto.PastMarkets = markets
                .Where(m => !isUpcoming(m))
                .OrderByDescending(m => m.StartDate)
                .Take(6)
                .Select(m => ToMarketDTO(m, null))
                .ToList();
            return dto;
        }

        // 出攤場次：報名通過且已付款，市集審核通過且已上架或已結束（下架的不公開）
        // Markets.Status：1 已上架、3 已結束；Payments.PaymentStatus：1 已付款
        private IQueryable<BrandMarketRow> AppearancesQuery(List<int> vendorIds)
        {
            return from a in _context.VendorApplications
                   join m in _context.Markets on a.MarketId equals m.MarketId
                   join p in _context.Payments on a.PaymentId equals p.PaymentId
                   where vendorIds.Contains(a.VendorId)
                         && a.ReviewStatus == 1
                         && p.PaymentStatus == 1
                         && m.ReviewStatus == 3
                         && (m.Status == 1 || m.Status == 3)
                   select new BrandMarketRow
                   {
                       VendorId = a.VendorId,
                       MarketId = m.MarketId,
                       Name = m.MarketName,
                       PosterUrl = m.PosterUrl,
                       StartDate = m.StartDate??DateTime.MinValue,
                       EndDate = m.EndDate ?? DateTime.MinValue,
                       City = m.City,
                       Status = m.Status,
                       // 主辦方正式公布攤位安排前不顯示攤位編號
                       BoothNumber = m.BoothAssignmentPublishedAt != null ? a.BoothNumber : null
                   };
        }

        // 還沒結束的場次：上架中，且結束日是今天或之後
        private static readonly System.Linq.Expressions.Expression<Func<BrandMarketRow, bool>> UpcomingOnly =
            m => m.Status == 1 && m.EndDate >= TaiwanTime.Today;

        private static BrandMarketDTO ToMarketDTO(BrandMarketRow m, string? boothNumber)
        {
            return new BrandMarketDTO
            {
                MarketId = m.MarketId,
                Name = m.Name,
                PosterUrl = m.PosterUrl,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                City = m.City,
                BoothNumber = boothNumber
            };
        }

        // 市集詳情的「參與品牌」：報名通過且已付款，攤位資料完整（有公開）的攤商
        // VendorApplication.ReviewStatus 1 已通過；Payments.PaymentStatus 1 已付款
        public async Task<List<MarketBrandDTO>> GetMarketBrandsAsync(int marketId)
        {
            var rows = await (
                from a in _context.VendorApplications
                join p in _context.Payments on a.PaymentId equals p.PaymentId
                join v in PublicVendors() on a.VendorId equals v.VendorId
                join c in _context.Categories on a.CategoryId equals c.CategoryId
                where a.MarketId == marketId && a.ReviewStatus == 1 && p.PaymentStatus == 1
                orderby a.BoothNumber, v.VendorName
                select new { v.VendorId, v.VendorName, v.LogoImage, v.Description, c.CategoryName })
                .ToListAsync();

            // 攤商宣布這場臨時不出攤（VendorMarketAbsences），品牌仍列出，前端標示「本場暫停出攤」
            Dictionary<int, string> absences = await _context.VendorMarketAbsences
                .Where(a => a.MarketId == marketId)
                .ToDictionaryAsync(a => a.VendorId, a => a.Reason);

            return rows.Select(r => new MarketBrandDTO
            {
                StallId = r.VendorId,
                Brand = r.VendorName,
                Logo = r.LogoImage,
                CategoryName = r.CategoryName,
                Description = ToSummary(r.Description),
                IsAbsent = absences.ContainsKey(r.VendorId),
                AbsenceReason = absences.GetValueOrDefault(r.VendorId)
            }).ToList();
        }

        // ── 會員追蹤品牌 ────────────────────────────────────

        public async Task<int?> GetMemberIdAsync(int accountId)
        {
            return await _context.Members
                .Where(m => m.AccountId == accountId)
                .Select(m => (int?)m.MemberId)
                .FirstOrDefaultAsync();
        }

        // 追蹤（重複追蹤不會出錯）；品牌未公開回 null
        public async Task<BrandFollowDTO?> FollowAsync(int memberId, int stallId)
        {
            if (!await IsPublicAsync(stallId))
                return null;

            if (!await _context.MemberBrandFollows.AnyAsync(f => f.MemberId == memberId && f.VendorId == stallId))
            {
                _context.MemberBrandFollows.Add(new MemberBrandFollow
                {
                    MemberId = memberId,
                    VendorId = stallId,
                    CreatedTime = TaiwanTime.Now
                });
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    // 同時按了兩次：主鍵重複代表已經追蹤，結果相同
                }
            }
            return await GetFollowAsync(memberId, stallId);
        }

        // 取消追蹤；品牌未公開也可以取消，避免攤商資料變不完整後會員取消不了
        public async Task<BrandFollowDTO> UnfollowAsync(int memberId, int stallId)
        {
            await _context.MemberBrandFollows
                .Where(f => f.MemberId == memberId && f.VendorId == stallId)
                .ExecuteDeleteAsync();
            return await GetFollowAsync(memberId, stallId);
        }

        private async Task<BrandFollowDTO> GetFollowAsync(int memberId, int stallId)
        {
            return new BrandFollowDTO
            {
                IsFollowing = await _context.MemberBrandFollows.AnyAsync(f => f.MemberId == memberId && f.VendorId == stallId),
                FollowerCount = await _context.MemberBrandFollows.CountAsync(f => f.VendorId == stallId)
            };
        }

        // 介紹的第一段，超過 60 字截斷
        private static string ToSummary(string? description)
        {
            string first = (description ?? "").Trim().Split('\n')[0].Trim();
            return first.Length > 60 ? first.Substring(0, 60) + "…" : first;
        }

        private class BrandMarketRow
        {
            public int VendorId { get; set; }
            public int MarketId { get; set; }
            public string Name { get; set; } = null!;
            public string? PosterUrl { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string City { get; set; } = null!;
            public int Status { get; set; }
            public string? BoothNumber { get; set; }
        }
    }
}
