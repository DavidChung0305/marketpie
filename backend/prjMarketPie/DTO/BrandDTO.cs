using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // GET /api/brands 的查詢條件（query string）
    public class BrandQueryDTO
    {
        // 比對品牌名稱、介紹與分類名稱
        [StringLength(50, ErrorMessage = "搜尋文字最多 50 個字")]
        public string? Keyword { get; set; }

        // 分類群組，例如「文創手作」
        [StringLength(20, ErrorMessage = "分類群組格式錯誤")]
        public string? CategoryGroup { get; set; }

        // upcoming：近期出攤優先；newest：最新加入；name：品牌名稱
        [RegularExpression("^(upcoming|newest|name)$", ErrorMessage = "排序方式只能是 upcoming、newest 或 name")]
        public string Sort { get; set; } = "upcoming";

        [Range(1, int.MaxValue, ErrorMessage = "頁數至少為 1")]
        public int Page { get; set; } = 1;

        [Range(1, 48, ErrorMessage = "每頁筆數須介於 1 到 48")]
        public int PageSize { get; set; } = 12;
    }

    // GET /api/brands 回傳的品牌列表
    public class BrandListDTO
    {
        public List<BrandListItemDTO> Items { get; set; } = new();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }
    }

    public class BrandListItemDTO
    {
        public int StallId { get; set; }

        public string Brand { get; set; } = null!;

        public string? Logo { get; set; }

        // 第一張攤位照片
        public string? CoverPhoto { get; set; }

        // 品牌介紹第一段，最多 60 字
        public string Summary { get; set; } = "";

        public List<string> Categories { get; set; } = new();

        // 第一個分類的群組
        public string? CategoryGroup { get; set; }

        // 下一場出攤，沒有排定為 null
        public BrandNextMarketDTO? NextMarket { get; set; }
    }

    public class BrandNextMarketDTO
    {
        public int MarketId { get; set; }

        public string Name { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public string City { get; set; } = null!;
    }

    // GET /api/brands/{stallId} 回傳的品牌詳情；不含負責人、電話、商品價格
    public class BrandDetailDTO
    {
        public int StallId { get; set; }

        public string Brand { get; set; } = null!;

        public string? Logo { get; set; }

        public string? Description { get; set; }

        public List<string> Photos { get; set; } = new();

        public List<BrandCategoryDTO> Categories { get; set; } = new();

        public List<BrandProductDTO> Products { get; set; } = new();

        // 即將出攤，日期由近到遠
        public List<BrandMarketDTO> UpcomingMarkets { get; set; } = new();

        // 出攤紀錄，由新到舊，最多 6 筆
        public List<BrandMarketDTO> PastMarkets { get; set; } = new();

        public int FollowerCount { get; set; }

        // 一般會員登入時才可能是 true
        public bool IsFollowing { get; set; }
    }

    public class BrandCategoryDTO
    {
        public int CategoryId { get; set; }

        public string Name { get; set; } = null!;

        public string? CategoryGroup { get; set; }
    }

    public class BrandProductDTO
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string Picture { get; set; } = null!;
    }

    public class BrandMarketDTO
    {
        public int MarketId { get; set; }

        public string Name { get; set; } = null!;

        public string? PosterUrl { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string City { get; set; } = null!;

        // 主辦方還沒排攤位時是 null；出攤紀錄不顯示
        public string? BoothNumber { get; set; }
    }
}
