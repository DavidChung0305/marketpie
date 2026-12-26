using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class CMemberProfileDTO
    {
        // 帳密欄位
        [DisplayName("帳號")]
        [Required(ErrorMessage = "請輸入Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        [StringLength(100, ErrorMessage = "Email不可超過100個字元")]
        public string AccountEmail { get; set; } = null!;

        // 一般會員需填寫的欄位
        [DisplayName("姓名")]
        [Required(ErrorMessage = "請輸入姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名需為2~50字元")]
        public string Name { get; set; } = null!;

        [DisplayName("暱稱")]
        [StringLength(50, ErrorMessage = "暱稱不可超過50字元")]
        public string? NickName { get; set; }

        [DisplayName("手機")]
        [Required(ErrorMessage = "請輸入手機號碼")]
        [RegularExpression(@"^09[0-9]{8}$", ErrorMessage = "請輸入正確的手機號碼")]
        public string Phone { get; set; } = null!;

        [DisplayName("頭像")]
        public string? ProfileImage { get; set; }
    }
}
