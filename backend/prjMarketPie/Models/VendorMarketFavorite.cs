using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorMarketFavorite
{
    public int VendorId { get; set; }

    public int MarketId { get; set; }

    public DateTime CreatedTime { get; set; }
}
