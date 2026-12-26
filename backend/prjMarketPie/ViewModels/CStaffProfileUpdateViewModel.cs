using prjMarketPie.Helpers;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CStaffProfileUpdateViewModel : IValidatableObject // 此 interface 會通知 ViewModel 要驗證的除了 [Required] 還有自訂驗證要做
    {
        [DisplayName("姓名")]
        [Required(ErrorMessage = "請輸入姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名需為2~50字元")]
        public string StaffName { get; set; } = "";

        [DisplayName("電話")]
        [Required(ErrorMessage = "請輸入手機號碼")]
        [RegularExpression(@"^09[0-9]{8}$", ErrorMessage = "手機格式不正確")]
        public string Phone { get; set; } = "";

        [DisplayName("生日")]
        [Required(ErrorMessage = "請輸入您的生日")]
        public DateOnly? Birth { get; set; }

        // 自訂生日驗證規則
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Birth.HasValue && Birth.Value > DateOnly.FromDateTime(TaiwanTime.Today))
            { 
                yield return new ValidationResult("生日不可晚於今天", new[] {nameof(Birth)});
            }
        }
    }
}
