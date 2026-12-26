using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class LogInLog
{
    public long LogInLogId { get; set; }

    public int AccountId { get; set; }

    public DateTime LogInTime { get; set; }

    public bool IsSuccess { get; set; }

    public string? Ipaddress { get; set; }

    public string? FailureReason { get; set; }
}
