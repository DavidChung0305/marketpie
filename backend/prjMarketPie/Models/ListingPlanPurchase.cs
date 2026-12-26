using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class ListingPlanPurchase
{
    public int PurchaseId { get; set; }

    public int OrganizerId { get; set; }

    public int ListingPlanId { get; set; }

    public decimal PurchasePrice { get; set; }

    public DateTime PurchasedTime { get; set; }

    public int? PaymentId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime ExpireDate { get; set; }
}
