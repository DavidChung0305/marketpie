using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorEvent
{
    public int VendorEventId { get; set; }

    public int VendorId { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly EventDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string City { get; set; } = null!;

    public string? District { get; set; }

    public string? Address { get; set; }

    public string? Note { get; set; }

    public bool IsNotified { get; set; }

    public bool IsCancelled { get; set; }

    public string? CancelReason { get; set; }

    public DateTime? CancelledTime { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }
}
