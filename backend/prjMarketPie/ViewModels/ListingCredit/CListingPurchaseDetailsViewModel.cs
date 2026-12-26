using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels.ListingCredit
{
    public class CListingPurchaseDetailsViewModel
    {
        [Key]
        public int PurchaseId { get; set; }

        public int OrganizerId { get; set; }

        [DisplayName("主辦單位")]
        public string OrganizerName { get; set; } = null!;

        [DisplayName("方案名稱")]
        public string PlanName { get; set; } = null!;

        [DisplayName("購買金額")]
        public decimal PurchasePrice { get; set; }

        [DisplayName("購買時間")]
        public DateTime PurchasedTime { get; set; }

        [DisplayName("生效日期")]
        public DateTime StartDate { get; set; }

        [DisplayName("到期日期")]
        public DateTime ExpireDate { get; set; }

        [DisplayName("購買額度")]
        public int ListingQuota { get; set; }

        [DisplayName("已使用額度")]
        public int UsedCredits { get; set; }

        [DisplayName("剩餘額度")]
        public int RemainingCredits { get; set; }

        [DisplayName("狀態")]
        public string StatusText { get; set; } = null!;

        // 此筆購買的額度使用紀錄
        public List<CUsageRecord> UsageRecords { get; set; } = new();
    }
    public class CUsageRecord
    {
        public int CreditUsageId { get; set; }

        public string MarketNo { get; set; } = null!;

        public string MarketName { get; set; } = null!;

        public DateTime UsedTime { get; set; }
    }
}
