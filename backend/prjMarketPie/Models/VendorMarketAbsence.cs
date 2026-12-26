using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorMarketAbsence
{
    public int VendorId { get; set; }

    public int MarketId { get; set; }

    public string Reason { get; set; } = null!;

    public DateTime CreatedTime { get; set; }
}
