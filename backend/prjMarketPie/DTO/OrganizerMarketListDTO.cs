namespace prjMarketPie.DTO
{
    public class OrganizerMarketListDTO
    {
        public int MarketId { get; set; }
        public string MarketNo { get; set; } = "";
        public string MarketName { get; set; } = "";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime? ApplicationStartDate { get; set; }
        public DateTime? ApplicationEndDate { get; set; }

        public string? City { get; set; }
        public string? District { get; set; }

        public string? PosterUrl { get; set; }

        public int Status { get; set; }
        public int ReviewStatus { get; set; }

        public DateTime CreatedTime { get; set; }

        public decimal? BoothFee { get; set; }
        public int? BoothLimit { get; set; }
        public string? ReviewNote { get; set; }
    }
}