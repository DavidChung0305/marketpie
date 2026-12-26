using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class COrganizerProfileUpdateDTO
    {
        [DisplayName("主辦方/公司名稱")]
        [Required(ErrorMessage = "主辦方/公司名稱")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "名稱需為2~50字元")]
        public string OrganizerName { get; set; } = null!;

        [DisplayName("聯絡人")]
        [Required(ErrorMessage = "請輸入聯絡人姓名")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名需為2~50字元")]
        public string ContactName { get; set; } = null!;

        [DisplayName("聯絡電話")]
        [Required(ErrorMessage = "請輸入電話")]
        [RegularExpression(@"^(09[0-9]{8}|0[0-9]{1,2}-?[0-9]{6,8})$", ErrorMessage = "請輸入正確的電話號碼")]
        public string ContactPhone { get; set; } = null!;

        [DisplayName("品牌介紹")]
        [StringLength(500, ErrorMessage = "品牌介紹不可超過500個字元")]
        public string? Description { get; set; }

        [DisplayName("品牌Logo")]
        public string? LogoImage { get; set; }
        // 資料庫存的 Logo 網址
        [DisplayName("品牌網站")]
        [StringLength(200, ErrorMessage = "品牌網站不可超過200個字元")]
        public string? OrganizerWeb { get; set; }
        // 使用者新選擇的 Logo 圖片
        [DisplayName("上傳品牌Logo")]
        public IFormFile? LogoFile { get; set; }
    }
}
