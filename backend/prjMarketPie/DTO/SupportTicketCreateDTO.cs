using System.ComponentModel.DataAnnotations;


namespace prjMarketPie.DTO
{
    public class SupportTicketCreateDTO
    {
        [Required(ErrorMessage = "請填寫問題主旨")]
        [StringLength(100, ErrorMessage = "主旨長度不能超過100個字元")]
        public string Subject { get; set; } = null!;

        [Required(ErrorMessage = "請填寫問題詳細說明")]
        [StringLength(1000, ErrorMessage = "詳細內容長度不能超過1000個字元")]
        public string Description { get; set; } = null!;
        public int? MarketId { get; set; }

        [Required(ErrorMessage = "請選擇問題類別")]
        [Range(1,9,ErrorMessage = "請選擇有效的問題類別")]
        public int CategoryId { get; set; }
    }
}
