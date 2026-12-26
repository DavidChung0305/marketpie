using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels.ListingCredit
{
    public class CListingCreditIndexViewModel
    {
        [Key]
        public int OrganizerId { get; set; }

        [DisplayName("主辦單位")]
        public string OrganizerName { get; set; } = null!;

        [DisplayName("目前可用額度")]
        public int AvailableCredits { get; set; }

        [DisplayName("最近到期日")]
        public DateTime? NearestExpireDate { get; set; }


        //[DisplayName("刊登方案累計消費")]
        //public decimal TotalPurchaseAmount { get; set; }

    }
}
