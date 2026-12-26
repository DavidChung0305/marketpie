using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class AccountSuspension
{
    public int SuspensionId { get; set; }

    public int AccountId { get; set; }

    public int StaffId { get; set; }

    public string Reason { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }
}
