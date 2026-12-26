using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CVerifyRegisterOtpDTO
    {
        [Required(ErrorMessage = "請輸入 Email")]
        [EmailAddress(ErrorMessage = "Email 格式不正確")]
        public string AccountEmail { get; set; } = null!;

        [Required(ErrorMessage = "請輸入驗證碼")]
        [RegularExpression(@"^[0-9]{6}$",
            ErrorMessage = "驗證碼必須為6位數字")]
        public string Otp { get; set; } = null!;
    }
}
