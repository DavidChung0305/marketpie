using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorRecord
{
    public int VendorRecordId { get; set; }

    public int VendorId { get; set; }

    public int MarketId { get; set; }

    public int AttendanceStatus { get; set; }

    public string? ViolationRecord { get; set; }

    public int VendorRating { get; set; }

    public bool IsBlackListed { get; set; }

    public string? BlackListedReason { get; set; }

    public DateTime CreatedTime { get; set; }
}
