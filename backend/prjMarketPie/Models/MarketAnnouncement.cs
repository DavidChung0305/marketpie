using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketAnnouncement
{
    public int AnnouncementId { get; set; }

    public int MarketId { get; set; }

    public int OrganizerId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime PublishTime { get; set; }

    public DateTime? ExpireTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }
}
