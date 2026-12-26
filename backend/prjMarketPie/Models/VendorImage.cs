using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorImage
{
    public int VendorImageId { get; set; }

    public int VendorId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public int SortOrder { get; set; }

    public DateTime CreatedTime { get; set; }
}
