using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class ListingPlan
{
    public int ListingPlanId { get; set; }

    public string PlanName { get; set; } = null!;

    public decimal Price { get; set; }

    public int ListingQuota { get; set; }

    public int ValidMonths { get; set; }

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public int CreatedStaffId { get; set; }
}
