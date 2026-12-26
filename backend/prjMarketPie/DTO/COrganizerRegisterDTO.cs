using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class COrganizerRegisterDTO
    {
        // 帳密欄位
        [DisplayName("帳號")]
        [Required(ErrorMessage = "請輸入Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        [StringLength(100, ErrorMessage = "Email不可超過100個字元")]
        public string AccountEmail { get; set; } = null!;

        [DisplayName("密碼")]
        [Required(ErrorMessage = "請輸入密碼")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "密碼長度需為8~20個字元")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*[0-9]).+$", ErrorMessage = "密碼須包含英文字母與數字")]
        public string Password { get; set; } = null!;

        [DisplayName("確認密碼")]
        [Required(ErrorMessage = "請再次輸入密碼")]
        [Compare("Password", ErrorMessage = "密碼輸入不一致，請再確認")]
        public string ConfirmPassword { get; set; } = null!;

        // 主辦方需填寫的欄位
        [DisplayName("主辦方/公司名稱")]
        [Required(ErrorMessage = "主辦方/公司名稱")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "名稱需為2~50字元")]
        public string OrganizerName { get; set; } = null!;

        [DisplayName("聯絡人")]
        [Required(ErrorMessage = "請輸入聯絡人姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "聯絡人姓名需為2~50字元")]
        public string ContactName { get; set; } = null!;

        [DisplayName("聯絡電話")]
        [Required(ErrorMessage = "請輸入電話")]
        [RegularExpression(@"^(09[0-9]{8}|0[0-9]{1,2}-?[0-9]{6,8})$", ErrorMessage = "請輸入正確的電話號碼")]
        public string ContactPhone { get; set; } = null!;

        [DisplayName("統一編號")]
        [Required(ErrorMessage = "請輸入統一編號")]
        [RegularExpression(@"^([0-9]{8})$", ErrorMessage = "統一編號需為8位數字")]
        public string? TaxId { get; set; } = null!;
    }
}
