using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CChangePasswordDTO
    {
        [Required(ErrorMessage = "請輸入目前的密碼")]
        public string OldPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入新密碼")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "密碼長度需為8~20個字元")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*[0-9]).+$", ErrorMessage = "密碼須包含英文字母與數字")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "請再次輸入新密碼")]
        [Compare("NewPassword", ErrorMessage = "密碼輸入不一致，請再確認")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
