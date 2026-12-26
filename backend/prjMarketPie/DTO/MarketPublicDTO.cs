using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // GET /api/markets 的查詢條件（query string）
    public class MarketQueryDTO
    {
        // 比對市集名稱、介紹、地址、主辦方名稱與招募分類名稱
        [StringLength(50, ErrorMessage = "搜尋文字最多 50 個字")]
        public string? Keyword { get; set; }

        // 縣市，「台」和「臺」視為相同
        [StringLength(10, ErrorMessage = "縣市格式錯誤")]
        public string? City { get; set; }

        // 招募分類的群組，例如「文創手作」
        [StringLength(20, ErrorMessage = "分類群組格式錯誤")]
        public string? CategoryGroup { get; set; }

        // 活動期間和 [DateFrom, DateTo] 有重疊就算符合
        public DateTime? DateFrom { get; set; }

        public DateTime? DateTo { get; set; }

        // date：活動日期由近到遠；name：市集名稱；newest：最新上架
        [RegularExpression("^(date|name|newest)$", ErrorMessage = "排序方式只能是 date、name 或 newest")]
        public string Sort { get; set; } = "date";

        [Range(1, int.MaxValue, ErrorMessage = "頁數至少為 1")]
        public int Page { get; set; } = 1;

        [Range(1, 48, ErrorMessage = "每頁筆數須介於 1 到 48")]
        public int PageSize { get; set; } = 12;
    }

    // GET /api/markets 回傳的市集列表
    public class MarketListDTO
    {
        public List<MarketListItemDTO> Items { get; set; } = new();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }
    }

    public class MarketListItemDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        // 海報；沒有海報用第一張活動照片；都沒有為 null
        public string? CoverUrl { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        // 不含縣市與區
        public string? Address { get; set; }

        public string OrganizerName { get; set; } = null!;

        // 招募分類的群組，不重複
        public List<string> CategoryGroups { get; set; } = new();

        public List<string> Categories { get; set; } = new();

        public int BoothFee { get; set; }

        // upcoming 尚未開放、open 招募中、full 已額滿、closed 已截止
        public string RecruitmentStatus { get; set; } = null!;
    }

    // GET /api/markets/{id} 回傳的公開市集詳情；不含主辦方負責人、電話
    public class MarketPublicDetailDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string? PosterUrl { get; set; }

        // 活動照片，依 SortOrder
        public List<string> Photos { get; set; } = new();

        // open 還沒結束；ended 已結束（Status 3 已過期，或已過 EndDate 當天）
        public string State { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public List<MarketScheduleDTO> Schedules { get; set; } = new();

        public string? City { get; set; }

        public string? District { get; set; }

        // 不含縣市與區
        public string? Address { get; set; }

        // 招募分類
        public List<MarketCategoryDTO> Categories { get; set; } = new();

        public MarketOrganizerDTO Organizer { get; set; } = null!;

        public MarketRecruitmentDTO Recruitment { get; set; } = null!;

        // 參與品牌：報名通過且已付款、攤位資料完整（特色品牌有公開）的攤商
        public List<MarketBrandDTO> Brands { get; set; } = new();
    }

    public class MarketScheduleDTO
    {
        public DateTime Date { get; set; }

        // HH:mm
        public string StartTime { get; set; } = null!;

        public string EndTime { get; set; } = null!;
    }

    public class MarketCategoryDTO
    {
        public int CategoryId { get; set; }

        public string Name { get; set; } = null!;
    }

    public class MarketOrganizerDTO
    {
        public int OrganizerId { get; set; }

        public string Name { get; set; } = null!;

        public string? LogoUrl { get; set; }

        public string? Website { get; set; }

        // 這場市集的聯絡窗口 Email（Markets.ContactEmail）
        public string? ContactEmail { get; set; }
    }

    public class MarketRecruitmentDTO
    {
        // upcoming、open、full、closed；活動已結束一律是 closed
        public string Status { get; set; } = null!;

        public DateTime ApplicationStartDate { get; set; }

        public DateTime ApplicationEndDate { get; set; }

        public int BoothFee { get; set; }

        public int BoothLimit { get; set; }

        public int RemainingBooths { get; set; }

        // 公尺
        public decimal? BoothWidth { get; set; }

        public decimal? BoothDepth { get; set; }

        public string? Requirements { get; set; }

        public string? BoothLayoutUrl { get; set; }
    }

    public class MarketBrandDTO
    {
        public int StallId { get; set; }

        public string Brand { get; set; } = null!;

        public string? Logo { get; set; }

        // 報名這場市集時選的分類
        public string CategoryName { get; set; } = null!;

        // 品牌介紹第一段，最多 60 字
        public string Description { get; set; } = "";

        // 攤商宣布這場臨時不出攤
        public bool IsAbsent { get; set; }

        public string? AbsenceReason { get; set; }
    }
}
