using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels.ListingPlan
{
    public class CListingPlanDetailsViewModel
    {
        [Key]
        public int ListingPlanId { get; set; }

        [Required(ErrorMessage = "請輸入方案名稱")]
        [DisplayName("方案名稱")]
        public string PlanName { get; set; } = "";

        [Range(0, double.MaxValue, ErrorMessage = "價格不可小於0")]
        [DisplayName("方案價格")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "刊登額度至少為1")]
        [DisplayName("刊登額度")]
        public int ListingQuota { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "有效月數至少1個月")]
        [DisplayName("有效月數")]
        public int ValidMonths { get; set; }

        [Required(ErrorMessage = "請輸入方案說明")]
        [DisplayName("說明")]
        public string Description { get; set; } = "";


        [DisplayName("狀態")]
        public bool IsActive { get; set; }

        [DisplayName("建立時間")]
        public DateTime CreatedTime { get; set; }

        [DisplayName("最後修改時間")]
        public DateTime? UpdatedTime { get; set; }

        [DisplayName("建立人員編號")]
        public int CreatedStaffId { get; set; }

        [DisplayName("建立人員")]
        public string CreatedStaffName { get; set; } = "";

    }
}
