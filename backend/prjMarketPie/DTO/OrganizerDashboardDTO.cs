namespace prjMarketPie.DTO
{
    public class OrganizerDashboardDTO
    {
        // 統計卡片
        public int MarketCount { get; set; }
        public int PendingReviewMarketCount { get; set; }
        public int ReturnedMarketCount { get; set; }
        public int PendingApplicationCount { get; set; }

        // 待完成攤位安排
        public List<OrganizerDashboardMarketDTO> PendingBoothMarkets { get; set; } = new();

        // 待處理報名
        public List<OrganizerDashboardApplicationDTO> PendingApplications { get; set; } = new();

        // 即將到來的市集
        public List<OrganizerDashboardMarketDTO> UpcomingMarkets { get; set; } = new();

        // 刊登額度
        public OrganizerDashboardListingCreditDTO ListingCredit { get; set; } = new();
    }

    public class OrganizerDashboardMarketDTO
    {
        public int MarketId { get; set; }
        public string MarketName { get; set; } = "";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ApplicationEndDate { get; set; }

        public string? City { get; set; }
        public string? District { get; set; }

        public int ReviewStatus { get; set; }

        public int PendingApplicationCount { get; set; }
        public int ApprovedApplicationCount { get; set; }
        public int BoothLimit { get; set; }

        // 攤位安排
        public DateTime? BoothAssignmentDeadline { get; set; }
        public int PaidVendorCount { get; set; }
        public int AssignedBoothCount { get; set; }
        public bool BoothAssignmentCompleted { get; set; }
    }

    public class OrganizerDashboardApplicationDTO
    {
        public int ApplicationId { get; set; }
        public string VendorName { get; set; } = "";
        public string MarketName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public DateTime AppliedAt { get; set; }
    }

    public class OrganizerDashboardListingCreditDTO
    {
        public int AvailableCredits { get; set; }
        public int NearestExpireCredits { get; set; }
        public DateTime? NearestExpireDate { get; set; }
    }
}
