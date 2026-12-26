using Microsoft.AspNetCore.Mvc.Rendering;
using prjMarketPie.Models.Wraps;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CUserFormViewModel
    {
        public CAccountWrap AccountWrap { get; set; } = new CAccountWrap();
        public COrganizerWrap OrganizerWrap { get; set; } = new COrganizerWrap();
        public CVendorWrap VendorWrap { get; set; } = new CVendorWrap();
        public CMemberWrap MemberWrap { get; set; } = new CMemberWrap();
        // 共用欄位
        public int AccountId 
        {
            get {return AccountWrap.AccountId; }
            set { AccountWrap.AccountId = value; } 
        }
        [DisplayName("帳號")]
        public string AccountEmail
        {
            get { return AccountWrap.AccountEmail; }
            set { AccountWrap.AccountEmail = value; }
        }
        public int Status
        {
            get { return AccountWrap.Status; }
            set { AccountWrap.Status = value; }
        }
        [DisplayName("帳號狀態")]
        public string StatusName { get; set; } = null!;
        [DisplayName("創建日期")]
        public DateTime CreatedTime
        {
            get { return AccountWrap.CreatedTime; }
            set { AccountWrap.CreatedTime = value; }
        }
        [DisplayName("身分")]
        public string RoleName { get; set; } = null!;
        [DisplayName("公司名稱/姓名")]
        public string Name { get; set; } = null!;
        [DisplayName("聯絡人")]
        public string? ContactName { get; set; }
        [DisplayName("聯絡電話")]
        public string? ContactPhone { get; set; }
        [DisplayName("統一編號")]
        public string? TaxId { get; set; }
    }
}
