using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class OrganizerMarketDraftCreateDTO
    {
        [Required(ErrorMessage = "請輸入市集名稱")]
        [StringLength(60, ErrorMessage = "市集名稱最多60個字元")]
        public string MarketName { get; set; } = "";

        [StringLength(2000)]
        public string? Description { get; set; }

        public string? PosterUrl { get; set; }

        [EmailAddress]
        [StringLength(200)]
        public string? ContactEmail { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime? ApplicationStartDate { get; set; }
        public DateTime? ApplicationEndDate { get; set; }

        [StringLength(20)]
        public string? City { get; set; }

        [StringLength(20)]
        public string? District { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [Range(0, 1000000)]
        public decimal? BoothFee { get; set; }

        [Range(1, 10000)]
        public int? BoothLimit { get; set; }

        [StringLength(2000)]
        public string? RecruitmentRequirements { get; set; }

        public string? BoothLayoutUrl { get; set; }

        public decimal? BoothWidth { get; set; }
        public decimal? BoothDepth { get; set; }

        //別張表的資料
        // 市集招募類別
        public List<int> CategoryIds { get; set; } = new();

        // 每日活動時間
        public List<OrganizerMarketScheduleDTO> Schedules { get; set; } = new();

        // 攤位編號
        public List<string> BoothNumbers { get; set; } = new();
    }
}
