using Microsoft.VisualBasic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CStaffListViewModel
    {
        public int StaffId { get; set; }
        [DisplayName("身分")]
        public string RoleName { get; set; } = null!;
        [DisplayName("帳號")]
        public string AccountEmail { get; set; } = null!;
        [DisplayName("姓名")]
        public string StaffName { get; set; } = null!;
        [DisplayName("電話")]
        public string Phone { get; set; } = null!;
        [DisplayName("生日")]
        public DateOnly Birth { get; set; }
        [DisplayName("帳號狀態")]
        public string StatusName { get; set; } = null!;
        [DisplayName("入職日")]
        public DateTime CreatedTime { get; set; }
    }
}
