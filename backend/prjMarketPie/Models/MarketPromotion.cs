using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketPromotion
{
    public int MarketPromotionId { get; set; }

    public int MarketId { get; set; }

    public int PromotionPlanId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Status { get; set; }

    public int? PaymentId { get; set; }

    public decimal DailyPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public string? BannerImageUrl { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }
}
