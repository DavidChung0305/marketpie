using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Vendor
{
    public int VendorId { get; set; }

    public int AccountId { get; set; }

    public int RoleId { get; set; }

    public string VendorName { get; set; } = null!;

    public string ContactName { get; set; } = null!;

    public string ContactPhone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Description { get; set; }

    public string? LogoImage { get; set; }

    public string? VendorWeb { get; set; }

    public string? TaxId { get; set; }

    public DateTime CreatedTime { get; set; }

    public int? CategoryId { get; set; }
}
