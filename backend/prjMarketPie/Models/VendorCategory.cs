using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorCategory
{
    public int VendorId { get; set; }

    public int CategoryId { get; set; }

    public DateTime CreatedTime { get; set; }
}
