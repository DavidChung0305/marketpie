using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Permission
{
    public int PermissionId { get; set; }

    public string PermissionCode { get; set; } = null!;

    public string PermissionName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }
}
