using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorApplication
{
    public int VendorApplicationId { get; set; }

    public string ApplicationNo { get; set; } = null!;

    public int MarketId { get; set; }

    public int VendorId { get; set; }

    public int CategoryId { get; set; }

    public string ProductDescription { get; set; } = null!;

    public bool NeedElectricity { get; set; }

    public string? ElectricityNote { get; set; }

    public string? SpecialRequest { get; set; }

    public string? BoothNumber { get; set; }

    public string? ReviewNote { get; set; }

    public int ReviewStatus { get; set; }

    public DateTime? ReviewTime { get; set; }

    public bool IsRead { get; set; }

    public int? PaymentId { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public string? SubmittedSnapshot { get; set; }
}
