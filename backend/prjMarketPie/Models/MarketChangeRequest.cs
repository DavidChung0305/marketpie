using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketChangeRequest
{
    public int ChangeRequestId { get; set; }

    public int MarketId { get; set; }

    public string RequestContent { get; set; } = null!;

    public byte Status { get; set; }

    public string? AdminNote { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? ProcessedTime { get; set; }

    public int? ProcessedBy { get; set; }
}
