using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Organizer
{
    public int OrganizerId { get; set; }

    public int AccountId { get; set; }

    public int RoleId { get; set; }

    public string OrganizerName { get; set; } = null!;

    public string ContactName { get; set; } = null!;

    public string ContactPhone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Description { get; set; }

    public string? LogoImage { get; set; }

    public string? OrganizerWeb { get; set; }

    public string? TaxId { get; set; }

    public DateTime CreatedTime { get; set; }
}
