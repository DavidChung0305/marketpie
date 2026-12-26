namespace prjMarketPie.DTO
{
    public class SupportTicketDTO
    {
        public int TicketId { get; set; }
        public string TicketNo { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Status { get; set; }
        public string StatusName { get; set; } = null!;
        public int? StaffId { get; set; }
        public string? Reply { get; set; }
        public string CreatedTime { get; set; } = null!;
        public string? UpdatedTime { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
    }
}
