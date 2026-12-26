using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // 行事曆的查詢區間（query string）；攤商後台與公開品牌頁共用
    // 不給就是今天起一年內；區間最多 366 天
    public class CalendarQueryDTO
    {
        public DateTime? From { get; set; }

        public DateTime? To { get; set; }
    }

    // 行事曆的一天：平台市集（報名通過且已付款）一天一筆，攤商自填行程一筆
    public class CalendarItemDTO
    {
        // market：平台市集；event：攤商自填行程
        public string Source { get; set; } = null!;

        // source 是 market 時是 MarketID，event 時是 VendorEventID
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public DateTime Date { get; set; }

        // HH:mm；市集沒有設定每日時間時是 null
        public string? StartTime { get; set; }

        public string? EndTime { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        // 不含縣市與區
        public string? Address { get; set; }

        public string? Note { get; set; }

        // 平台市集的攤位編號；主辦方還沒排或是自填行程時是 null
        public string? BoothNumber { get; set; }

        // 臨時不出攤
        public bool IsCancelled { get; set; }

        public string? CancelReason { get; set; }
    }

    // POST、PUT /api/vendor/events
    public class VendorEventSaveDTO
    {
        [Required(ErrorMessage = "請輸入行程名稱")]
        [StringLength(50, ErrorMessage = "行程名稱最多 50 個字")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "請選擇日期")]
        public DateOnly? EventDate { get; set; }

        [Required(ErrorMessage = "請輸入開始時間")]
        [RegularExpression("^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "時間格式是 HH:mm")]
        public string StartTime { get; set; } = null!;

        [Required(ErrorMessage = "請輸入結束時間")]
        [RegularExpression("^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "時間格式是 HH:mm")]
        public string EndTime { get; set; } = null!;

        [Required(ErrorMessage = "請選擇縣市")]
        [StringLength(10, ErrorMessage = "縣市格式錯誤")]
        public string City { get; set; } = null!;

        [StringLength(10, ErrorMessage = "鄉鎮市區格式錯誤")]
        public string? District { get; set; }

        [StringLength(100, ErrorMessage = "地點最多 100 個字")]
        public string? Address { get; set; }

        [StringLength(200, ErrorMessage = "說明最多 200 個字")]
        public string? Note { get; set; }
    }

    // POST /api/vendor/calendar/cancel：宣布臨時不出攤
    public class CalendarCancelDTO
    {
        [Required(ErrorMessage = "請指定行程")]
        [RegularExpression("^(market|event)$", ErrorMessage = "source 只能是 market 或 event")]
        public string Source { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "請指定行程")]
        public int Id { get; set; }

        [Required(ErrorMessage = "請輸入不出攤的原因")]
        [StringLength(100, ErrorMessage = "原因最多 100 個字")]
        public string Reason { get; set; } = null!;
    }

    // POST /api/vendor/announcements
    public class VendorAnnouncementCreateDTO
    {
        [Required(ErrorMessage = "請輸入公告標題")]
        [StringLength(50, ErrorMessage = "公告標題最多 50 個字")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "請輸入公告內容")]
        [StringLength(500, ErrorMessage = "公告內容最多 500 個字")]
        public string Content { get; set; } = null!;
    }

    public class VendorAnnouncementDTO
    {
        public int AnnouncementId { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public DateTime CreatedTime { get; set; }
    }

    // GET /api/brands/{id}/announcements 的查詢條件
    public class PageQueryDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "頁數至少為 1")]
        public int Page { get; set; } = 1;

        [Range(1, 48, ErrorMessage = "每頁筆數須介於 1 到 48")]
        public int PageSize { get; set; } = 5;
    }

    public class VendorAnnouncementListDTO
    {
        public List<VendorAnnouncementDTO> Items { get; set; } = new();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }
    }

    // PUT、DELETE /api/brands/{id}/follow 的回應
    public class BrandFollowDTO
    {
        public bool IsFollowing { get; set; }

        public int FollowerCount { get; set; }
    }
}
