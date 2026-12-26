using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels.ListingPlan
{
    public class CListingPlanViewModel 
    {
        [Key]
        public int ListingPlanId { get; set; }

        [Required(ErrorMessage = "請輸入方案名稱")]
        [StringLength(60,ErrorMessage ="方案名稱最多60個字元")]
        [RegularExpression(@"^[\u4e00-\u9fa5a-zA-Z0-9\s\-_()（）]+$",
          ErrorMessage = "方案名稱包含不允許的特殊符號")]
        [DisplayName("方案名稱")]
        public string? PlanName { get; set; } 

        [Required(ErrorMessage = "請輸入方案價格")]
        [Range(0,int.MaxValue,ErrorMessage ="價格不可小於0")]
        [DisplayName("方案價格")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "請輸入刊登額度")]
        [Range(1, 100, ErrorMessage = "刊登額度需介於1~100")]
        [DisplayName("刊登額度")]
        public int? ListingQuota { get; set; }

        [Required(ErrorMessage = "請輸入有效月數")]
        [Range(1, 100, ErrorMessage = "有效月數需介於1~100個月")]
        [DisplayName("有效月數")]
        public int? ValidMonths { get; set; }

        [Required(ErrorMessage = "請輸入方案說明")]
        [StringLength(500, ErrorMessage = "方案說明最多500個字元")]
        [DisplayName("說明")]
        public string Description { get; set; } 

        [Required(ErrorMessage = "請選擇方案是否啟用")]
        [DisplayName("狀態")]
        public bool IsActive { get; set; }

        
    }
}
