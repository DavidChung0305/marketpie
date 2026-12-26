using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // PUT /api/vendor/stall：整包更新攤位（基本資料、分類、照片、商品）
    // 驗證規則跟前台 VendorProfile.vue 一致，長度以資料庫欄位為準
    public class VendorStallUpdateDTO
    {
        [Required(ErrorMessage = "請輸入品牌名稱")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "品牌名稱需為2~60個字")]
        public string Brand { get; set; } = null!;

        [Required(ErrorMessage = "請輸入負責人姓名")]
        [StringLength(40, ErrorMessage = "負責人姓名不可超過40個字")]
        public string Owner { get; set; } = null!;

        [Required(ErrorMessage = "請輸入聯絡電話")]
        [RegularExpression(@"^09\d{8}$", ErrorMessage = "請輸入 09 開頭的 10 碼手機號碼")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "請輸入品牌介紹")]
        [StringLength(500, ErrorMessage = "品牌介紹不可超過500個字")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "請上傳攤商大頭照")]
        [StringLength(255, ErrorMessage = "圖片網址過長")]
        public string Logo { get; set; } = null!;

        [Required(ErrorMessage = "請選擇攤商分類")]
        [MinLength(1, ErrorMessage = "請選擇攤商分類")]
        public List<int> CategoryIds { get; set; } = new();

        [Required(ErrorMessage = "請上傳攤位照片")]
        [MinLength(3, ErrorMessage = "攤位照片至少 3 張")]
        public List<string> Photos { get; set; } = new();

        [Required(ErrorMessage = "請新增商品")]
        [MinLength(1, ErrorMessage = "至少新增 1 項商品")]
        public List<VendorProductUpdateDTO> Products { get; set; } = new();
    }

    public class VendorProductUpdateDTO
    {
        // 有 Id：更新既有商品；沒有 Id：新增商品
        public int? Id { get; set; }

        [Required(ErrorMessage = "請輸入商品名稱")]
        [StringLength(50, ErrorMessage = "商品名稱不可超過50個字")]
        public string Name { get; set; } = null!;

        [Range(1, 99999999, ErrorMessage = "商品價格需大於 0")]
        public int Price { get; set; }

        [Required(ErrorMessage = "請輸入商品說明")]
        [StringLength(500, ErrorMessage = "商品說明不可超過500個字")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "請上傳商品圖片")]
        [StringLength(255, ErrorMessage = "圖片網址過長")]
        public string Picture { get; set; } = null!;
    }
}
