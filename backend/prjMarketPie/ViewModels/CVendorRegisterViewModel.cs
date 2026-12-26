using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using prjMarketPie.Models.Wraps;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CVendorRegisterViewModel
    {
        [ValidateNever]
        public CAccountWrap AccountWrap { get; set; } = new CAccountWrap();
        [ValidateNever]
        public CVendorWrap VendorWrap { get; set; } = new CVendorWrap();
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
        // 主辦方需填寫的欄位
        [DisplayName("攤商/公司名稱")]
        [Required(ErrorMessage = "攤商/公司名稱")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "名稱需為2~50字元")]
        public string VendorName
        {
            get { return VendorWrap.VendorName; }
            set { VendorWrap.VendorName = value; }
        }
        [DisplayName("聯絡人")]
        [Required(ErrorMessage = "請輸入聯絡人姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名需為2~50字元")]
        public string ContactName
        {
            get { return VendorWrap.ContactName; }
            set { VendorWrap.ContactName = value; }
        }
        [DisplayName("聯絡電話")]
        [Required(ErrorMessage = "請輸入電話")]
        [RegularExpression(@"^09[0-9]{8}|0[0-9]{1,2}-?[0-9]{6,8}$", ErrorMessage = "請輸入正確的電話號碼")]
        public string ContactPhone
        {
            get { return VendorWrap.ContactPhone; }
            set { VendorWrap.ContactPhone = value; }
        }
        [DisplayName("品牌介紹")]
        [StringLength(500, ErrorMessage = "品牌介紹不可超過500個字元")]
        public string? Description
        {
            get { return VendorWrap.Description; }
            set { VendorWrap.Description = value; }
        }
        [DisplayName("品牌Logo")]
        public string? LogoImage
        {
            get { return VendorWrap.LogoImage; }
            set { VendorWrap.LogoImage = value; }
        }
        [DisplayName("品牌網站")]
        [StringLength(200, ErrorMessage = "品牌網站不可超過200個字元")]
        public string? VendorWeb
        {
            get { return VendorWrap.VendorWeb; }
            set { VendorWrap.VendorWeb = value; }
        }
        [DisplayName("統一編號")]
        [Required(ErrorMessage = "請輸入統一編號")]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "統一編號需為8位數字")]
        public string? TaxId
        {
            get { return VendorWrap.TaxId; }
            set { VendorWrap.TaxId = value; }
        }

        [DisplayName("主要分類")]
        [Required(ErrorMessage = "請選擇攤位分類")]
        public int? CategoryId
        {
            get { return VendorWrap.CategoryId; }
            set { VendorWrap.CategoryId = value; }
        }
    }
}
