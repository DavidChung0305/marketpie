using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class ListingCreditUsage
{
    public int CreditUsageId { get; set; }

    public int MarketId { get; set; }

    public int PurchaseId { get; set; }

    public DateTime UsedTime { get; set; }

    public DateTime? ReturnedTime { get; set; }

    public string? ReturnReason { get; set; }
}
