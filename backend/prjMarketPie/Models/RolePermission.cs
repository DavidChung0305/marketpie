using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }

    public bool IsActive { get; set; }
}
