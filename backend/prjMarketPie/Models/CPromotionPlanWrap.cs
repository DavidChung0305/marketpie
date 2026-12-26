using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace prjMarketPie.Models
{
    public class CPromotionPlanWrap
    {
        private PromotionPlan _promotionPlan;

        public PromotionPlan PromotionPlan {
            get {  return _promotionPlan; } set { _promotionPlan = value; }
        }

        public CPromotionPlanWrap() {
         _promotionPlan = new PromotionPlan();
        }

        [Key]
        public int PromotionPlanId
        {
            get { return _promotionPlan.PromotionPlanId; }
            set { _promotionPlan.PromotionPlanId = value; }
        }

        [Required(ErrorMessage = "請輸入方案名稱")]
        [DisplayName("方案名稱")]
        [StringLength(50, ErrorMessage = "方案名稱不可超過50個字")]
        [RegularExpression(@"^[一-龥a-zA-Z0-9\s\-_（）()，。！？、·]+$",
            ErrorMessage = "方案名稱不得包含 < > \" ' & ; / \\ {{ }} 等特殊符號")]
        public string PlanName { get { return _promotionPlan.PlanName; } set { _promotionPlan.PlanName = value; }
        }

        [Required(ErrorMessage = "請輸入每日價格")]
        [DisplayName("每日價格")]
        [Range(1, 99999, ErrorMessage = "每日價格須介於 1 至 99999元 之間")]
        public decimal? DailyPrice {
            get { return _promotionPlan.DailyPrice; }
            set { _promotionPlan.DailyPrice = value ?? 0; }
        }

        [Required(ErrorMessage = "請輸入方案描述")]
        [DisplayName("方案描述")]
        [RegularExpression(@"^[一-龥a-zA-Z0-9\s\-_,.!?:;（）()【】，。！？、·…—\r\n]+$",
            ErrorMessage = "方案描述不得包含 < > \" ' & / \\ {{ }} 等特殊符號")]
        public string Description
        {
            get { return _promotionPlan.Description; }
            set { _promotionPlan.Description = value; }
        }
        
        [DisplayName("方案啟用")]
        public bool IsActive
        {
            get { return _promotionPlan.IsActive; }
            set { _promotionPlan.IsActive = value; }
        }

        [DisplayName("建立時間")]
        public DateTime CreatedTime {
            get { return _promotionPlan.CreatedTime; }
            set { _promotionPlan.CreatedTime = value; }
        }

        [DisplayName("更新時間")]
        public DateTime? UpdatedTime {
            get { return _promotionPlan.UpdatedTime; }
            set { _promotionPlan.UpdatedTime = value; }
        }

        // 由 Controller 依登入者帶入，不由表單輸入
        [DisplayName("建立人員")]
        public int? CreatedStaffId
        {
            get { return _promotionPlan.CreatedStaffId; }
            set { _promotionPlan.CreatedStaffId = value ?? 0; }
        }



    }
}
