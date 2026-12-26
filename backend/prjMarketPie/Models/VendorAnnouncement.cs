using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorAnnouncement
{
    public int VendorAnnouncementId { get; set; }

    public int VendorId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime CreatedTime { get; set; }
}
