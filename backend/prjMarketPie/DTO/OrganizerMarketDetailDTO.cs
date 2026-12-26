namespace prjMarketPie.DTO
{
    public class OrganizerMarketDetailDTO
    {
        public int MarketId { get; set; }
        public string MarketNo { get; set; } = "";
        public string MarketName { get; set; } = "";

        public string? Description { get; set; }
        public string? PosterUrl { get; set; }
        public string? ContactEmail { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ApplicationStartDate { get; set; }
        public DateTime? ApplicationEndDate { get; set; }

        public string? City { get; set; }
        public string? District { get; set; }
        public string? Address { get; set; }

        public decimal? BoothFee { get; set; }
        public int? BoothLimit { get; set; }

        public string? RecruitmentRequirements { get; set; }
        public string? BoothLayoutUrl { get; set; }
        public decimal? BoothWidth { get; set; }
        public decimal? BoothDepth { get; set; }

        // 攤位安排階段
        public DateTime? BoothAssignmentStartedAt { get; set; }
        public DateTime? BoothAssignmentPublishedAt { get; set; }

        public int Status { get; set; }
        public int ReviewStatus { get; set; }
        public string? ReviewNote { get; set; }
        // 退回修改的補件截止時間
        public DateTime? CorrectionDeadline { get; set; }

        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public DateTime? SubmittedTime { get; set; }
        public DateTime? ReviewedTime { get; set; }

        //其他表的資料
        // 招募類別
        public List<int> CategoryIds { get; set; } = new();

        // 每日活動時間
        public List<OrganizerMarketScheduleDTO> Schedules { get; set; } = new();

        // 攤位編號
        public List<string> BoothNumbers { get; set; } = new();

        // 攤位詳細資訊（包含分配狀態）
        public List<OrganizerMarketBoothDTO> Booths { get; set; } = new();
    }
}