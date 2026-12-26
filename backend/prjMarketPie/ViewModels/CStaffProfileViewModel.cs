using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CStaffProfileViewModel
    {
        public int StaffId { get; set; }

        public string AccountEmail { get; set; } = "";

        [Required(ErrorMessage = "請輸入員工姓名")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "姓名長度需介於2至50字")]
        public string StaffName { get; set; } = "";

        [Required(ErrorMessage = "請輸入手機號碼")]
        [RegularExpression(@"^09[0-9]{8}$",
            ErrorMessage = "請輸入正確的手機號碼")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "請選擇生日")]
        public DateOnly Birth { get; set; }

        public string RoleName { get; set; } = "";

        public string StatusName { get; set; } = "";

        public DateTime CreatedTime { get; set; }


    }
}
