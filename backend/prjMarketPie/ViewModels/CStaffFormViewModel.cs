using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using prjMarketPie.Models;
using prjMarketPie.Models.Wraps;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CStaffFormViewModel
    {
        [ValidateNever]
        public CAccountWrap AccountWrap { get; set; } = new CAccountWrap();
        [ValidateNever]
        public CStaffWrap StaffWrap { get; set; } = new CStaffWrap();
        public int StaffId
        {
            get { return StaffWrap.StaffId; }
            set { StaffWrap.StaffId = value; }
        }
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
        [DisplayName("初始密碼")]
        [Required(ErrorMessage = "請輸入密碼")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "密碼長度需為8~20個字元")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*[0-9]).+$", ErrorMessage = "密碼須包含英文字母與數字")]
        public string Password
        {
            get { return AccountWrap.Password; }
            set { AccountWrap.Password = value; }
        }
        [DisplayName("身分")]
        [Required(ErrorMessage = "請選擇身分")]
        public int RoleId
        {
            get { return StaffWrap.RoleId; }
            set { StaffWrap.RoleId = value; }
        }
        // 身分的下拉式選單
        public List<SelectListItem> RoleList { get; set; } = new List<SelectListItem> ();

        [DisplayName("姓名")]
        [Required(ErrorMessage = "請輸入姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名需為2~50字元")]
        public string StaffName
        {
            get { return StaffWrap.StaffName; }
            set { StaffWrap.StaffName = value; }
        }
        [DisplayName("電話")]
        [Required(ErrorMessage = "請輸入電話")]
        [RegularExpression(@"^09[0-9]{8}$", ErrorMessage = "請輸入正確的手機號碼")]
        public string Phone
        {
            get { return StaffWrap.Phone; }
            set { StaffWrap.Phone = value; }
        }
        [DisplayName("生日")]
        [Required(ErrorMessage = "請設定生日")]
        public DateOnly Birth
        {
            get { return StaffWrap.Birth; }
            set { StaffWrap.Birth = value; }
        }
        public int Status
        {
            get { return AccountWrap.Status; }
            set { AccountWrap.Status = value; }
        }
        [DisplayName("帳號狀態")]
        public string? StatusName { get; set; }
        [DisplayName("入職日")]
        public DateTime CreatedTime
        {
            get { return StaffWrap.CreatedTime; }
            set { StaffWrap.CreatedTime = value; }
        }
    }
}
