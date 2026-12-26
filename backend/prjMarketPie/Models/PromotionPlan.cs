using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class PromotionPlan
{
    public int PromotionPlanId { get; set; }

    public string PlanName { get; set; } = null!;

    public decimal DailyPrice { get; set; }

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public int CreatedStaffId { get; set; }
}
