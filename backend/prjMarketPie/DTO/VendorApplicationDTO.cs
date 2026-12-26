namespace prjMarketPie.DTO
{
    // GET /api/applications、/api/applications/{id} 回傳給前台「我的申請」的報名資料
    public class VendorApplicationDTO
    {
        public int Id { get; set; }

        public string ApplicationNo { get; set; } = null!;

        // pending 待審核 / approved 審核通過 / rejected 不通過
        public string ReviewStatus { get; set; } = null!;

        // null 尚未開始 / unpaid 待繳費 / paid 已繳費 / expired 逾期未繳費（報名已失效）/ refunded 已退款
        public string? PaymentStatus { get; set; }

        // 繳費期限（審核通過起算第 4 天 23:59:59，不晚於市集開始前一天）；只有 unpaid、expired 有值
        public DateTime? PaymentDeadline { get; set; }

        public string? ReviewNote { get; set; }

        public string? BoothNumber { get; set; }

        public DateTime CreatedTime { get; set; }

        // 報名內容
        public string Brand { get; set; } = null!;

        public string Owner { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Category { get; set; }

        public string ProductDescription { get; set; } = null!;

        public bool NeedElectricity { get; set; }

        public string? ElectricityNote { get; set; }

        public string? SpecialRequest { get; set; }

        public VendorApplicationMarketDTO Market { get; set; } = null!;

        // 送出當下的攤位資料與文件；只有 GET /api/applications/{id} 會附上，列表是 null
        public ApplicationSnapshotDTO? Snapshot { get; set; }

        // 資料庫的快照 JSON，Service 轉成 Snapshot 用，不回傳給前台
        [System.Text.Json.Serialization.JsonIgnore]
        public string? SnapshotJson { get; set; }

        // Service 算繳費期限用，不回傳給前台
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime? ReviewTime { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime? MarketStartDate { get; set; }
    }

    public class VendorApplicationMarketDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string City { get; set; } = null!;

        public string Address { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal BoothFee { get; set; }

        public string? PosterUrl { get; set; }

        // 攤位配置圖；和攤位編號一起顯示，讓攤商知道自己的位置
        public string? BoothLayoutUrl { get; set; }

        // open 進行中 / ended 已結束（過了結束日當天，或已過期）/ removed 已下架；ended、removed 在前台算歷史紀錄
        public string State { get; set; } = null!;
    }
}
