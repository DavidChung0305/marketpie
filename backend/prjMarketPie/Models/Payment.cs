using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public string PaymentNo { get; set; } = null!;

    public decimal Amount { get; set; }

    public int PaymentType { get; set; }

    public int PaymentMethod { get; set; }

    public int PaymentStatus { get; set; }

    public string? TransactionNo { get; set; }

    public DateTime? PaidTime { get; set; }

    public DateTime? ConfirmedTime { get; set; }

    public int? ConfirmedStaffId { get; set; }

    public DateTime CreatedTime { get; set; }
}
