using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CMarketReviewViewModel
    {
        public int MarketId { get; set; }

        [DisplayName("市集名稱")]
        public string MarketName { get; set; } = "";

        [DisplayName("主辦單位")]
        public string OrganizerName { get; set; } = "";

        [DisplayName("目前審核狀態")]
        public string ReviewStatusText { get; set; } = "";

        [Range(2, 4, ErrorMessage = "請選擇有效的審核結果")]
        [Required(ErrorMessage = "請選擇審核結果")]
        public int? ReviewStatus { get; set; }


        [StringLength(500, ErrorMessage = "審核訊息最多500個字元")]
        public string? ReviewNote { get; set; }
    }
}
