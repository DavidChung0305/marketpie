using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketImage
{
    public int MarketImageId { get; set; }

    public int MarketId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public int SortOrder { get; set; }

    public DateTime CreatedTime { get; set; }
}
