using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MemberBrandFollow
{
    public int MemberId { get; set; }

    public int VendorId { get; set; }

    public DateTime CreatedTime { get; set; }
}
