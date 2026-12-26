namespace prjMarketPie.DTO
{
    public class OrganizerListingPurchaseDTO
    {
        public int PurchaseId { get; set; }
        public string PlanName { get; set; } = "";
        public decimal Price { get; set; }

        public DateTime PurchasedTime { get; set; }
        public DateTime ExpireDate { get; set; }

        public int ListingQuota { get; set; }
        public int UsedQuota { get; set; }

        public List<OrganizerListingUsageDTO> UsageRecords { get; set; } = new();
    }

    public class OrganizerListingUsageDTO
    {
        public int UsageId { get; set; }
        public int MarketId { get; set; }

        public string MarketName { get; set; } = "";
        public string MarketNo { get; set; } = "";

        public DateTime UsedTime { get; set; }
        public DateTime? ReturnedTime { get; set; }
    }
}