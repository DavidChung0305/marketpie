using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CLoginDTO
    {
        [Required(ErrorMessage = "請輸入Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        public string AccountEmail { get; set; } = string.Empty;
        [Required(ErrorMessage = "請輸入密碼")]
        public string Password { get; set; } = string.Empty;
    }
}
