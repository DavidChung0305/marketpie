
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class OrganizerListingPurchaseService
    {
        private readonly MarketpiedbContext _context;

        public OrganizerListingPurchaseService(
            MarketpiedbContext context)
        {
            _context = context;
        }

        // 取得指定主辦方的刊登方案購買紀錄
        public async Task<List<OrganizerListingPurchaseDTO>>
            GetPurchasesAsync(int organizerId)
        {
            // 1. 查詢已付款的購買紀錄與方案資料
            var purchases = await (
                from purchase in _context.ListingPlanPurchases.AsNoTracking()
                join plan in _context.ListingPlans.AsNoTracking()
                    on purchase.ListingPlanId equals plan.ListingPlanId
                where purchase.OrganizerId == organizerId
                      && purchase.PaymentId != null
                orderby purchase.PurchasedTime descending
                select new OrganizerListingPurchaseDTO
                {
                    PurchaseId = purchase.PurchaseId,
                    PlanName = plan.PlanName,
                    Price = purchase.PurchasePrice,
                    PurchasedTime = purchase.PurchasedTime,
                    ExpireDate = purchase.ExpireDate,
                    ListingQuota = plan.ListingQuota
                }
            ).ToListAsync();

            if (purchases.Count == 0)
                return purchases;

            // 2. 取得所有購買紀錄 ID
            var purchaseIds = purchases
                .Select(p => p.PurchaseId)
                .ToList();

            // 3. 一次查詢額度使用紀錄及市集資料
            var usages = await (
                from usage in _context.ListingCreditUsages.AsNoTracking()
                join market in _context.Markets.AsNoTracking()
                    on usage.MarketId equals market.MarketId
                where purchaseIds.Contains(usage.PurchaseId)
                orderby usage.UsedTime descending
                select new
                {
                    usage.PurchaseId,
                    Usage = new OrganizerListingUsageDTO
                    {
                        UsageId = usage.CreditUsageId,
                        MarketId = market.MarketId,
                        MarketName = market.MarketName,
                        MarketNo = market.MarketNo,
                        UsedTime = usage.UsedTime,
                        ReturnedTime = usage.ReturnedTime
                    }
                }
            ).ToListAsync();

            // 4. 按購買紀錄分組
            var usageLookup = usages
                .GroupBy(u => u.PurchaseId)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(u => u.Usage).ToList()
                );

            // 5. 組合購買紀錄與使用明細
            foreach (var purchase in purchases)
            {
                if (!usageLookup.TryGetValue(
                    purchase.PurchaseId,
                    out var records))
                {
                    continue;
                }

                purchase.UsageRecords = records;

                // 與 CListingCreditFactory.GetUsedCredits()
                // 採用相同計算規則
                // 已退回額度不計入目前已使用次數
                purchase.UsedQuota = records.Count(
                    usage => usage.ReturnedTime == null
                );
            }

            return purchases;
        }
    }
}
