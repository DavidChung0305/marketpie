using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CResendRegisterOtpDTO
    {
        [Required(ErrorMessage = "請輸入 Email")]
        [EmailAddress(ErrorMessage = "Email 格式不正確")]
        public string AccountEmail { get; set; } = null!;
    }
}
