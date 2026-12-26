using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorProduct
{
    public int ProductId { get; set; }

    public int VendorId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public string ProductPicture { get; set; } = null!;

    public string? ProductDescription { get; set; }

    public DateTime CreatedTime { get; set; }
}
