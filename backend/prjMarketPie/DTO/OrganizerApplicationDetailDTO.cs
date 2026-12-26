
namespace prjMarketPie.DTO
{
    public class OrganizerApplicationDetailDTO
    {
        // 報名基本資料
        public int Id { get; set; }
        public string ApplicationNo { get; set; } = "";

        // 市集資訊
        public int MarketId { get; set; }
        public string MarketName { get; set; } = "";
        public string? MarketNo { get; set; }
        public DateTime? MarketStartDate { get; set; }

        public DateTime? MarketEndDate { get; set; }

        public string? MarketAddress { get; set; }

        public decimal? MarketBoothFee { get; set; }

        // 攤商資訊
        public int VendorId { get; set; }
        public string VendorName { get; set; } = "";
        public string? VendorLogoUrl { get; set; }
        public string ContactName { get; set; } = "";
        public string ContactPhone { get; set; } = "";
        public string Email { get; set; } = "";
        public string? VendorDescription { get; set; }
        public string? VendorWeb { get; set; }

        // 報名送出當下的攤商資料快照
        public ApplicationSnapshotDTO? Snapshot { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string? SnapshotJson { get; set; }

        // 報名類別
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";

        // 報名內容
        public string ProductDescription { get; set; } = "";
        public bool NeedElectricity { get; set; }
        public string? ElectricityNote { get; set; }
        public string? SpecialRequest { get; set; }

        // 審核資訊
        // 0 待審核、1 通過、2 不通過
        public int ReviewStatus { get; set; }
        public string? ReviewNote { get; set; }
        public DateTime? ReviewTime { get; set; }
        public bool IsRead { get; set; }

        // 付款資訊
        public int? PaymentId { get; set; }
        public int? PaymentStatus { get; set; }
        public DateTime? PaidTime { get; set; }

        // 攤位安排
        public string? BoothNumber { get; set; }

        // 時間
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }
}
