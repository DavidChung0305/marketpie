using prjMarketPie.Helpers;
namespace prjMarketPie.Models.Factories
{
    public class CListingCreditFactory
    {
        private readonly MarketpiedbContext _context;
        public CListingCreditFactory(MarketpiedbContext context)
        {
            _context = context;
        }
        public decimal GetTotalPurchaseAmount(int organizerId)
        {
            //加總此主辦方所有已付款的刊登方案購買金額(PaymentId不為null的訂單)
            var purchases = _context.ListingPlanPurchases.Where(p => p.OrganizerId == organizerId && p.PaymentId != null);
            decimal totalAmount = 0;
            //查不到的 purchases會回傳空集合，就不會進foreach迴圈
            foreach (var p in purchases)
            {
                totalAmount += p.PurchasePrice;
            }
            return totalAmount;
        }
        public int GetAvailableCredits(int organizerId)
        { //計算此主辦方目前可用的刊登額度
            DateTime today = TaiwanTime.Today;
            var availablePurchases = _context.ListingPlanPurchases.Where(p => p.OrganizerId == organizerId && p.PaymentId != null && p.ExpireDate >= today && p.StartDate < today.AddDays(1)).ToList(); // 先完整取得資料，結束 DataReader 讀取

            int availableCredits = 0;
            foreach(var p in availablePurchases)
            {
                availableCredits += GetRemainingCredits(p.PurchaseId);
            }
            return availableCredits;
        }

        public int GetUsedCredits(int purchaseId)
        {
            return _context.ListingCreditUsages
                .Count(uc =>
                    uc.PurchaseId == purchaseId &&
                    uc.ReturnedTime == null);
        }
        public int GetRemainingCredits(int purchaseId)
        {
            var purchase = _context.ListingPlanPurchases
                .FirstOrDefault(p => p.PurchaseId == purchaseId);

            if (purchase == null)
                return 0;

            var plan = _context.ListingPlans
                .FirstOrDefault(lp => lp.ListingPlanId == purchase.ListingPlanId);

            if (plan == null)
                return 0;

            int usedCredits = GetUsedCredits(purchaseId);

            return Math.Max(0, plan.ListingQuota - usedCredits);
        }

        public string GetPurchaseStatusText(int purchaseId)
        {
            DateTime today = TaiwanTime.Today;
            var purchase = _context.ListingPlanPurchases.FirstOrDefault(p => p.PurchaseId == purchaseId);
            //FirstOrDefault可能回傳null
            if (purchase == null)
                return "查無購買紀錄";
            //判斷額度狀態
            if (purchase.PaymentId == null)
                return "尚未付款";
            if (purchase.ExpireDate < today)
                return "已到期";
            else if (purchase.StartDate >= today.AddDays(1))
                return "尚未生效";
            else
                return "使用中";
        }

        public DateTime? GetNearestExpireDate(int organizerId)
        {
            DateTime today = TaiwanTime.Today;

            var availablePurchases = _context.ListingPlanPurchases
                .Where(p => p.OrganizerId == organizerId
                         && p.PaymentId != null
                         && p.StartDate < today.AddDays(1)
                         && p.ExpireDate >= today)
                .ToList();

            DateTime? nearestExpireDate = null;

            foreach (var p in availablePurchases)
            {
                // 已經沒有剩餘額度的購買紀錄，不列入
                if (GetRemainingCredits(p.PurchaseId) <= 0)
                    continue;

                if (nearestExpireDate == null ||
                    p.ExpireDate < nearestExpireDate)
                {
                    nearestExpireDate = p.ExpireDate;
                }
            }

            return nearestExpireDate;
        }

        //主辦方實際還能送審幾場市集
        //public int GetAvailableSubmissionCredits(int organizerId)
        //{
        //    return GetAvailableCredits(organizerId);
        //}



    }
}
