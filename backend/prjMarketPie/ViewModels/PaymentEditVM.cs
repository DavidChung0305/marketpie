using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class PaymentEditVM
    {
        // 作為傳遞與驗證主鍵使用
        public int PaymentID { get; set; }

        [Display(Name = "付款單號")]
        [Required(ErrorMessage = "請輸入付款單號")]
        public string PaymentNo { get; set; } = null!;

        [Display(Name = "金額")]
        [Range(0, double.MaxValue, ErrorMessage = "金額必須大於0")]
        public decimal Amount { get; set; }

        [Display(Name = "付款類型")]
        public int PaymentType { get; set; }

        [Display(Name = "付款方式")]
        public int PaymentMethod { get; set; }

        [Display(Name = "付款狀態")]
        public int PaymentStatus { get; set; }

        [Display(Name = "交易序號")]
        public string? TransactionNo { get; set; }

        [Display(Name = "付款時間")]
        public DateTime? PaidTime { get; set; }

        [Display(Name = "建立時間")]
        public DateTime CreatedTime { get; set; }
    }
}