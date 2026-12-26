using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class PaymentCreateVM
    {
        [Display(Name = "付款單號")]
        [Required(ErrorMessage = "請輸入付款單號")]
        [StringLength(20, ErrorMessage = "單號長度不能超過 20 個字元")]
        public string PaymentNo { get; set; } = string.Empty;

        [Display(Name = "付款金額")]
        [Required(ErrorMessage = "請輸入金額")]
        [Range(1, 99999999, ErrorMessage = "金額必須大於 0")]
        public decimal Amount { get; set; }

        [Display(Name = "付款類型")]
        [Required(ErrorMessage = "請選擇付款類型")]
        public int PaymentType { get; set; }

        [Display(Name = "付款方式")]
        [Required(ErrorMessage = "請選擇付款方式")]
        public int PaymentMethod { get; set; }

        [Display(Name = "付款狀態")]
        [Required(ErrorMessage = "請選擇付款狀態")]
        public int PaymentStatus { get; set; }
    }
}