using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels.ListingCredit
{
    public class CListingCreditDetailsViewModel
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

        [DisplayName("購買額度")]
        public int ListingQuota { get; set; }

        [DisplayName("剩餘額度")]
        public int RemainingCredits { get; set; }

        //尚未生效／使用中／已到期
        [DisplayName("狀態")]
        public string StatusText { get; set; } = null!;
    }
}
