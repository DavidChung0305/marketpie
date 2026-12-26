using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public int AccountId { get; set; }

    public int RoleId { get; set; }

    public string StaffName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly Birth { get; set; }

    public DateTime CreatedTime { get; set; }
}
