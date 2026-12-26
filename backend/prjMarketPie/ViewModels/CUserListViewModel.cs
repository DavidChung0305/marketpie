using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CUserListViewModel
    {
        public int UserId { get; set; }
        public int AccountId { get; set; }
        [DisplayName("帳號")]
        public string AccountEmail { get; set; } = null!;
        [DisplayName("身分")]
        public string RoleName { get; set; } = null!;
        [DisplayName("公司名稱/姓名")]
        public string Name { get; set; } = null!;
        [DisplayName("聯絡人")]
        public string? ContactName { get; set; }
        [DisplayName("聯絡電話")]
        public string? ContactPhone { get; set; } = null!;
        [DisplayName("統一編號")]
        public string? TaxId { get; set; }
        [DisplayName("帳號狀態")]
        public string StatusName { get; set; } = null!;
        [DisplayName("創建日期")]
        public DateTime CreatedTime { get; set; }
    }
}
