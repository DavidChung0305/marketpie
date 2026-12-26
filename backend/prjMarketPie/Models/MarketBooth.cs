using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketBooth
{
    public int MarketBoothId { get; set; }

    public int MarketId { get; set; }

    public string BoothNumber { get; set; } = null!;

    public int? VendorApplicationId { get; set; }
}
