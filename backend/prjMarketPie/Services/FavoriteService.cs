using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 收藏市集：一般會員存 MemberMarketFavorites、攤商存 VendorMarketFavorites
    public class FavoriteService
    {
        private readonly MarketpiedbContext _context;
        private readonly MarketPublicService _marketService;
        private readonly MarketReminderService _reminderService;

        public FavoriteService(MarketpiedbContext context, MarketPublicService marketService,
            MarketReminderService reminderService)
        {
            _context = context;
            _marketService = marketService;
            _reminderService = reminderService;
        }

        // 收藏的人：一般會員有 MemberId、攤商有 VendorId，兩者只會有一個
        public record Owner(int AccountId, int? MemberId, int? VendorId);

        // 依 Session 的帳號與身分找出會員或攤商；找不到資料回 null
        public async Task<Owner?> GetOwnerAsync(int accountId, int roleId)
        {
            if (roleId == (int)CEnums.Role.一般會員)
            {
                int? memberId = await _context.Members
                    .Where(m => m.AccountId == accountId)
                    .Select(m => (int?)m.MemberId)
                    .FirstOrDefaultAsync();
                return memberId == null ? null : new Owner(accountId, memberId, null);
            }

            int? vendorId = await _context.Vendors
                .Where(v => v.AccountId == accountId)
                .Select(v => (int?)v.VendorId)
                .FirstOrDefaultAsync();
            return vendorId == null ? null : new Owner(accountId, null, vendorId);
        }

        private class FavoriteRow
        {
            public int MarketId { get; set; }
            public DateTime CreatedTime { get; set; }
        }

        private IQueryable<FavoriteRow> Favorites(Owner owner)
        {
            if (owner.MemberId != null)
                return _context.MemberMarketFavorites
                    .Where(f => f.MemberId == owner.MemberId)
                    .Select(f => new FavoriteRow { MarketId = f.MarketId, CreatedTime = f.CreatedTime });

            return _context.VendorMarketFavorites
                .Where(f => f.VendorId == owner.VendorId)
                .Select(f => new FavoriteRow { MarketId = f.MarketId, CreatedTime = f.CreatedTime });
        }

        public async Task<List<int>> GetIdsAsync(Owner owner)
        {
            return await Favorites(owner).Select(f => f.MarketId).ToListAsync();
        }

        // 收藏頁：還沒結束的在前（依開始日），已結束、已下架的在後（新的在前）
        // 草稿或未審核通過的市集不回（正常不會被收藏到）
        public async Task<List<FavoriteMarketDTO>> GetListAsync(Owner owner)
        {
            Dictionary<int, DateTime> favorites = (await Favorites(owner).ToListAsync())
                .ToDictionary(f => f.MarketId, f => f.CreatedTime);
            List<Market> markets = await _marketService.GetCompleteMarketsAsync(favorites.Keys.ToList());
            Dictionary<int, Market> byId = markets.ToDictionary(m => m.MarketId);
            List<MarketListItemDTO> items = await _marketService.ToListItemsAsync(markets);

            DateTime today = TaiwanTime.Today;
            return items
                .Select(item => ToFavorite(item, GetState(byId[item.Id], today), favorites[item.Id]))
                .OrderBy(f => f.State is "ended" or "unavailable")
                .ThenBy(f => f.State is "ended" or "unavailable" ? -f.StartDate.Ticks : f.StartDate.Ticks)
                .ToList();
        }

        // 只能收藏公開中的市集，找不到回 false；重複收藏不會出錯
        // 4 天內就要開始的，收藏當下補發活動提醒
        public async Task<bool> AddAsync(Owner owner, int marketId)
        {
            if (!await _marketService.IsListedAsync(marketId))
                return false;

            if (!await Favorites(owner).AnyAsync(f => f.MarketId == marketId))
            {
                if (owner.MemberId != null)
                    _context.MemberMarketFavorites.Add(new MemberMarketFavorite
                    {
                        MemberId = owner.MemberId.Value,
                        MarketId = marketId,
                        CreatedTime = TaiwanTime.Now
                    });
                else
                    _context.VendorMarketFavorites.Add(new VendorMarketFavorite
                    {
                        VendorId = owner.VendorId!.Value,
                        MarketId = marketId,
                        CreatedTime = TaiwanTime.Now
                    });

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    // 同時按兩次，另一個請求已經收藏
                    _context.ChangeTracker.Clear();
                }
            }

            await _reminderService.SendDueRemindersAsync(marketId, owner.AccountId);
            return true;
        }

        // 取消收藏；本來就沒收藏也不會出錯，已發出的提醒不收回
        public async Task RemoveAsync(Owner owner, int marketId)
        {
            if (owner.MemberId != null)
                await _context.MemberMarketFavorites
                    .Where(f => f.MemberId == owner.MemberId && f.MarketId == marketId)
                    .ExecuteDeleteAsync();
            else
                await _context.VendorMarketFavorites
                    .Where(f => f.VendorId == owner.VendorId && f.MarketId == marketId)
                    .ExecuteDeleteAsync();
        }

        // Markets.Status：1 已上架、3 已過期；其他（未上架、下架、強制下架）都算已下架
        private static string GetState(Market market, DateTime today)
        {
            if (market.Status == 3 || (market.Status == 1 && market.EndDate < today))
                return "ended";
            if (market.Status != 1)
                return "unavailable";
            return market.StartDate <= today ? "ongoing" : "upcoming";
        }

        private static FavoriteMarketDTO ToFavorite(MarketListItemDTO item, string state, DateTime favoritedTime)
        {
            return new FavoriteMarketDTO
            {
                Id = item.Id,
                Name = item.Name,
                CoverUrl = item.CoverUrl,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                City = item.City,
                District = item.District,
                Address = item.Address,
                OrganizerName = item.OrganizerName,
                CategoryGroups = item.CategoryGroups,
                Categories = item.Categories,
                BoothFee = item.BoothFee,
                RecruitmentStatus = item.RecruitmentStatus,
                State = state,
                FavoritedTime = favoritedTime
            };
        }
    }
}
