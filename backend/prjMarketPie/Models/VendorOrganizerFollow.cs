using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorOrganizerFollow
{
    public int VendorId { get; set; }

    public int OrganizerId { get; set; }

    public DateTime CreatedTime { get; set; }
}
