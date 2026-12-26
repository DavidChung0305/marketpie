namespace prjMarketPie.DTO
{
    public class OrganizerListingPlanDTO
    {
        public int ListingPlanId { get; set; }

        public string PlanName { get; set; } = "";

        public decimal Price { get; set; }

        public int ListingQuota { get; set; }

        public int ValidMonths { get; set; }

        public string? Description { get; set; }
    }
}
