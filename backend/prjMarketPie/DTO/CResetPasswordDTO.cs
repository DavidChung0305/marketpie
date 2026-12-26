using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CResetPasswordDTO
    {
        [Required(ErrorMessage = "缺少密碼重設驗證碼")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入新密碼")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "密碼長度需為8~20個字元")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*[0-9]).+$", ErrorMessage = "密碼須包含英文字母與數字")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "請再次輸入密碼")]
        [Compare("NewPassword", ErrorMessage = "密碼輸入不一致，請再確認")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
