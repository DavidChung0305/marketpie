using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using prjMarketPie.Models.Factories;

namespace prjMarketPie.Services
{
    public class ListingCreditService
    {
        private readonly MarketpiedbContext _context;
        private readonly CListingCreditFactory _factory;

        public ListingCreditService(MarketpiedbContext context)
        {
            _context = context;
            _factory = new CListingCreditFactory(context);
        }

        // 取得主辦方目前可用刊登額度
        public int GetAvailableCredits(int organizerId)
        {
            return _factory.GetAvailableCredits(organizerId);
        }

        // 取得最近到期日
        public DateTime? GetNearestExpireDate(int organizerId)
        {
            return _factory.GetNearestExpireDate(organizerId);
        }

        // 取得最近到期的剩餘刊登額度數量
        public int GetNearestExpireCredits(int organizerId)
        {
            DateTime today = TaiwanTime.Today;
            DateTime tomorrow = today.AddDays(1);

            // 先取得最近到期日
            DateTime? nearestExpireDate =
                _factory.GetNearestExpireDate(organizerId);

            if (nearestExpireDate == null)
                return 0;

            // 最近到期日的起點與隔天起點
            DateTime expireDay = nearestExpireDate.Value.Date;
            DateTime nextExpireDay = expireDay.AddDays(1);

            // 找出同一到期時間、已付款且目前生效的購買紀錄
            var purchases = _context.ListingPlanPurchases
                .Where(p =>
                    p.OrganizerId == organizerId &&
                    p.PaymentId != null &&
                    p.StartDate < tomorrow &&
                    /*如果 ExpireDate = 2026/10/15，那麼會在 2026/10/16 凌晨 00:00:00 開始過期*/
                    p.ExpireDate >= today &&
                    p.ExpireDate >= expireDay &&
                    p.ExpireDate < nextExpireDay)
                .ToList();

            int totalCredits = 0;

            foreach (var purchase in purchases)
            {
                totalCredits +=
                    _factory.GetRemainingCredits(purchase.PurchaseId);
            }

            return totalCredits;
        }

    }
}