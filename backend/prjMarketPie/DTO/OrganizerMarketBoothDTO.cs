namespace prjMarketPie.DTO
{
    public class OrganizerMarketBoothDTO
    {
        public int MarketBoothId { get; set; }

        public string BoothNumber { get; set; } = "";

        public int? VendorApplicationId { get; set; }

        public string? VendorName { get; set; }
    }
}
