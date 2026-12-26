using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int AccountId { get; set; }

    public int? MarketId { get; set; }

    public int NotificationType { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime? SendTime { get; set; }

    public DateTime? ScheduledTime { get; set; }

    public DateTime CreatedTime { get; set; }

    public int? VendorId { get; set; }

    // 品牌公告通知（NotificationType 6）對應的公告；刪除公告時一起刪除
    public int? VendorAnnouncementId { get; set; }
}
