using System.Diagnostics.Contracts;

namespace prjMarketPie.DTO
{
    // GET /api/notifications 的一筆通知
    public class NotificationDTO
    {
        public int NotificationId { get; set; }

        // 5 品牌新行程、6 品牌公告、7 臨時不出攤；1～4 是其他功能的通知
        public int Type { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public bool IsRead { get; set; }

        public DateTime SendTime { get; set; }

        // 相關的市集；點通知時有市集就到活動頁，沒有就到品牌頁
        public int? MarketId { get; set; }

        public int? VendorId { get; set; }

        public string? Brand { get; set; }

        public string? Logo { get; set; }

        //報名相關通知時帶入對應的報名 ID，供前台跳轉 /vendor/myapply/{id}
        public int? ApplicationId { get; set; }
    }

    public class NotificationListDTO
    {
        public List<NotificationDTO> Items { get; set; } = new();

        public int UnreadCount { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }
    }
}
