
namespace prjMarketPie.DTO
{
    public class OrganizerApplicationListDTO
    {
        // 報名基本資訊
        public int Id { get; set; }
        public string ApplicationNo { get; set; } = "";

        public int MarketId { get; set; }
        public string MarketName { get; set; } = "";

        // 攤商品牌
        public int VendorId { get; set; }
        public string VendorName { get; set; } = "";
        public string? VendorLogoUrl { get; set; }

        // 報名類別
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";

        // 審核資訊
        // 0 待審核、1 審核通過、2 審核不通過、3 逾時未繳費
        public int ReviewStatus { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedTime { get; set; }

        // 付款資訊
        // null 表示尚未關聯付款紀錄
        public int? PaymentId { get; set; }
        public int? PaymentStatus { get; set; }

        // 攤位安排
        public string? BoothNumber { get; set; }
    }
}
