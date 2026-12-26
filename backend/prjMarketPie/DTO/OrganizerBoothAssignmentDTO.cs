namespace prjMarketPie.DTO
{
    public class OrganizerBoothAssignmentDTO
    {
        public int MarketId { get; set; }
        public string MarketName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Address { get; set; } = "";
        public string? BoothLayoutUrl { get; set; }

        public List<BoothAssignmentItemDTO> Booths { get; set; } = new();
        public List<BoothAssignmentVendorDTO> Vendors { get; set; } = new();

        // 開始安排攤位時間
        public DateTime? BoothAssignmentStartedAt { get; set; }

        // 正式公布攤位安排時間
        public DateTime? BoothAssignmentPublishedAt { get; set; }
    }

    public class BoothAssignmentItemDTO
    {
        public int MarketBoothId { get; set; }
        public string BoothNumber { get; set; } = "";
        public int? VendorApplicationId { get; set; }
    }

    public class BoothAssignmentVendorDTO
    {
        public int ApplicationId { get; set; }
        public string ApplicationNo { get; set; } = "";

        public int VendorId { get; set; }
        public string VendorName { get; set; } = "";
        public string? VendorLogoUrl { get; set; }

        public string CategoryName { get; set; } = "";

        public bool NeedElectricity { get; set; }
        public string? ElectricityNote { get; set; }
        public string? SpecialRequest { get; set; }
    }
}