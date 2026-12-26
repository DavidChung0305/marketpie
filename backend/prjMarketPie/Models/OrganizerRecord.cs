using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class OrganizerRecord
{
    public int OrganizerRecordId { get; set; }

    public int OrganizerId { get; set; }

    public int VendorId { get; set; }

    public int MarketId { get; set; }

    public int OrganizerRating { get; set; }

    public bool IsBlackListed { get; set; }

    public string? BlackListedReason { get; set; }

    public DateTime CreatedTime { get; set; }
}
