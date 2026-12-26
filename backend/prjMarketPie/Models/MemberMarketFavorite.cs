using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MemberMarketFavorite
{
    public int MemberId { get; set; }

    public int MarketId { get; set; }

    public DateTime CreatedTime { get; set; }
}
