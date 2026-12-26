using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using prjMarketPie.Models;
using prjMarketPie.Models.Wraps;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CMemberRegisterViewModel
    {
        [ValidateNever]
        public CAccountWrap AccountWrap { get; set; } = new CAccountWrap();
        [ValidateNever]
        public CMemberWrap MemberWrap { get; set; } = new CMemberWrap();
        // 帳密欄位
        [DisplayName("帳號")]
        [Required(ErrorMessage = "請輸入Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        [StringLength(100, ErrorMessage = "Email不可超過100個字元")]
        public string AccountEmail
        {
            get { return AccountWrap.AccountEmail; }
            set { AccountWrap.AccountEmail = value; }
        }
        [DisplayName("密碼")]
        [Required(ErrorMessage = "請輸入密碼")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "密碼長度需為8~20個字元")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*[0-9]).+$", ErrorMessage = "密碼須包含英文字母與數字")]
        public string Password
        {
            get { return AccountWrap.Password; }
            set { AccountWrap.Password = value; }
        }
        [DisplayName("確認密碼")]
        [Required(ErrorMessage = "請再次輸入密碼")]
        [Compare("Password", ErrorMessage = "密碼輸入不一致，請再確認")]
        public string ConfirmPassword { get; set; } = null!;
        // 一般會員需填寫的欄位
        [DisplayName("姓名")]
        [Required(ErrorMessage = "請輸入姓名")]
        [StringLength(50, MinimumLength = 2,ErrorMessage = "姓名需為2~50字元")]
        public string Name
        {
            get { return MemberWrap.Name; }
            set { MemberWrap.Name = value; }
        }
        [DisplayName("暱稱")]
        [StringLength(30, ErrorMessage = "暱稱不可超過30個字元")]
        public string? NickName
        {
            get { return MemberWrap.NickName; }
            set { MemberWrap.NickName = value; }
        }
        [DisplayName("電話")]
        [Required(ErrorMessage = "請輸入電話")]
        [RegularExpression(@"^09[0-9]{8}$",ErrorMessage = "請輸入正確的手機號碼")]
        public string? Phone
        {
            get { return MemberWrap.Phone; }
            set { MemberWrap.Phone = value; }
        }
        [DisplayName("頭像照片")]
        public string? ProfileImage
        {
            get { return MemberWrap.ProfileImage; }
            set { MemberWrap.ProfileImage = value; }
        }
    }
}
