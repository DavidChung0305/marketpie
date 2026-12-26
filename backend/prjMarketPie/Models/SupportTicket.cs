using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class SupportTicket
{
    public int TicketId { get; set; }

    public string TicketNo { get; set; } = null!;

    public int AccountId { get; set; }

    public int? MarketId { get; set; }

    public string Subject { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Status { get; set; }

    public int? StaffId { get; set; }

    public string? Reply { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }
    public int CategoryId { get; set; }
}
