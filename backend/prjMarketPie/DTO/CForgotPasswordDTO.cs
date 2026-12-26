using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CForgotPasswordDTO
    {
        [Required(ErrorMessage = "請輸入Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        public string AccountEmail { get; set; } = string.Empty;
    }
}
