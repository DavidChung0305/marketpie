using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models
{
    public class CMarketWrap
    {
        private Market _market;
        public Market market { get { return _market; } set { _market = value; } }
        public CMarketWrap()
        {
            _market = new Market();
        }

        [Key]
        public int MarketId 
        { 
            get { return _market.MarketId; } 
            set { _market.MarketId = value; } 
        }

        [DisplayName("市集編號")]
        public string MarketNo
        {
            get { return _market.MarketNo; }
            set { _market.MarketNo = value; }
        }

        public int OrganizerId
        {
            get { return _market.OrganizerId; }
            set { _market.OrganizerId = value; }
        }
        [DisplayName("主辦單位")]
        public string OrganizerName { get; set; } = "";

        // 每日活動時間（僅供後台顯示）
        public List<MarketSchedule> Schedules { get; set; } = new();

        // 招募類別名稱（僅供後台顯示）
        public List<string> CategoryNames { get; set; } = new();

        [Required(ErrorMessage = "市集名稱不可為空白")]
        [StringLength(60, ErrorMessage = "市集名稱最多60個字元")]
        [RegularExpression(@"^[\u4e00-\u9fa5a-zA-Z0-9\s\-_()（）]+$",
          ErrorMessage = "市集名稱包含不允許的特殊符號")]
        [DisplayName("市集名稱")]
        public string MarketName
        {
            get { return _market.MarketName; }
            set { _market.MarketName = value; }
        }

        [StringLength(2000, ErrorMessage = "市集介紹最多2000個字元")]
        [DisplayName("市集介紹")]
        public string? Description
        {
            get { return _market.Description; }
            set { _market.Description = value; }
        }

        [DisplayName("市集海報")]
        public string? PosterUrl
        {
            get { return _market.PosterUrl; }
            set { _market.PosterUrl = value; }
        }

        [Required(ErrorMessage = "請填寫可聯絡的Email")]
        [EmailAddress(ErrorMessage = "Email格式不正確")]
        [StringLength(200, ErrorMessage = "Email長度不可超過200個字元")]
        [DisplayName("聯絡窗口Email")]
        public string ContactEmail
        {
            get { return _market.ContactEmail; }
            set { _market.ContactEmail = value; }
        }

        [DisplayName("活動開始時間")]
        public DateTime? StartDate
        {
            get { return _market.StartDate; }
            set { _market.StartDate = value; }
        }

        [DisplayName("活動結束時間")]
        public DateTime? EndDate
        {
            get { return _market.EndDate; }
            set { _market.EndDate = value; }
        }

        [DisplayName("報名開始時間")]
        public DateTime? ApplicationStartDate
        {
            get { return _market.ApplicationStartDate; }
            set { _market.ApplicationStartDate = value; }
        }

        [DisplayName("報名截止時間")]
        public DateTime? ApplicationEndDate
        {
            get { return _market.ApplicationEndDate; }
            set { _market.ApplicationEndDate = value; }
        }

        [Required(ErrorMessage = "請選擇城市")]
        [DisplayName("城市")]
        public string City
        {
            get { return _market.City; }
            set { _market.City = value; }
        }

        [Required(ErrorMessage = "請填寫行政區")]
        [StringLength(20, ErrorMessage = "行政區最多20個字元")]
        [DisplayName("行政區")]
        public string District
        {
            get { return _market.District; }
            set { _market.District = value; }
        }

        [Required(ErrorMessage = "請填寫詳細地址")]
        [StringLength(200, ErrorMessage = "詳細地址最多200個字元")]
        [DisplayName("詳細地址")]
        public string Address
        {
            get { return _market.Address; }
            set { _market.Address = value; }
        }

        [DisplayName("市集活動狀態")]
        public int Status
        {
            get { return _market.Status; }
            set { _market.Status = value; }
        }
        //0尚未上架 1已上架 2已下架 3已過期 4強制下架
        [DisplayName("市集活動狀態")]
        public string StatusText
        {
            get
            {
                if (Status == 0)
                    return "尚未上架";
                if (Status == 1)
                    return "已上架";
                if (Status == 2)
                    return "已下架";
                if (Status == 3)
                    return "已過期";
                if (Status == 4)
                    return "強制下架";

                return "未知";
            }
        }

        [DisplayName("審核狀態")]
        public int ReviewStatus
        {
            get { return _market.ReviewStatus; }
            set { _market.ReviewStatus = value; }
        }
        
        [DisplayName("審核狀態")]
        public string ReviewStatusText
        {
            get {
                if (ReviewStatus == 0)
                    return "草稿";
                if (ReviewStatus == 1)
                    return "待審核";
                if (ReviewStatus == 2)
                    return "退回修改";
                if (ReviewStatus == 3)
                    return "審核通過";
                if (ReviewStatus == 4)
                    return "審核不通過";

                return "未知";
            }
        }

        [DisplayName("審核訊息")]
        public string? ReviewNote
        {
            get { return _market.ReviewNote; }
            set { _market.ReviewNote = value; }
        }

        [DisplayName("審核時間")]
        public DateTime? ReviewedTime 
        { get { return _market.ReviewedTime; }
          set { _market.ReviewedTime = value; }
        }

        [DisplayName("最近送審時間")]
        public DateTime? SubmittedTime
        {
            get { return _market.SubmittedTime; }
            set { _market.SubmittedTime = value; }
        }

        [DisplayName("補件截止時間")]
        public DateTime? CorrectionDeadline
        {
            get { return _market.CorrectionDeadline; }
            set { _market.CorrectionDeadline = value; }
        }


        [DisplayName("審核人員")]
        public int? ReviewedBy 
        { get { return _market.ReviewedBy; }
          set { _market.ReviewedBy = value; }
        }

        // 審核人員姓名（僅供後台顯示）
        public string? ReviewerName { get; set; }

        [Required(ErrorMessage = "請輸入攤位費")]
        [DisplayName("攤位費")]
        [Range(0,1000000,ErrorMessage = "攤位費需在0到1,000,000之間")]
        public int? BoothFee
        {
            get { return (int?)_market.BoothFee; }
            set { _market.BoothFee = (decimal?)value; }
        }

        [Required(ErrorMessage = "請輸入招募攤位數")]
        [Range(1,10000,ErrorMessage = "招募攤位數需在1到1,0000之間")]
        [DisplayName("招募攤位數")]
        public int? BoothLimit
        {
            get { return _market.BoothLimit; }
            set { _market.BoothLimit = value; }
        }

        [DisplayName("攤位面寬(米)")]
        [Range(0, 99.99, ErrorMessage = "攤位面寬格式不正確")]
        public decimal? BoothWidth
        {
            get { return _market.BoothWidth; }
            set { _market.BoothWidth = value; }
        }

        [DisplayName("攤位深度(米)")]
        [Range(0, 99.99, ErrorMessage = "攤位深度格式不正確")]
        public decimal? BoothDepth
        {
            get { return _market.BoothDepth; }
            set { _market.BoothDepth = value; }
        }

        [Required(ErrorMessage = "招募條件不可為空白")]
        [StringLength(2000, ErrorMessage = "招募條件最多2000個字元")]
        [DisplayName("招募條件")]
        public string RecruitmentRequirements
        {
            get { return _market.RecruitmentRequirements; }
            set { _market.RecruitmentRequirements = value; }
        }

        [DisplayName("攤位配置圖")]
        public string? BoothLayoutUrl
        {
            get { return _market.BoothLayoutUrl; }
            set { _market.BoothLayoutUrl = value; }
        }

        [DisplayName("開始安排攤位時間")]
        public DateTime? BoothAssignmentStartedAt
        {
            get { return _market.BoothAssignmentStartedAt; }
            set { _market.BoothAssignmentStartedAt = value; }
        }

        [DisplayName("正式公布攤位時間")]
        public DateTime? BoothAssignmentPublishedAt
        {
            get { return _market.BoothAssignmentPublishedAt; }
            set { _market.BoothAssignmentPublishedAt = value; }
        }

        [DisplayName("攤位安排狀態")]
        public string BoothAssignmentStatusText
        {
            get
            {
                if (BoothAssignmentPublishedAt.HasValue)
                    return "已正式公布";

                if (BoothAssignmentStartedAt.HasValue)
                    return "安排中";

                return "尚未開始安排";
            }
        }

        // 攤位配置明細（僅供後台顯示）
        public List<CMarketBoothDetail> BoothDetails { get; set; } = new();

        public int AssignedBoothCount =>
            BoothDetails.Count(b => b.VendorApplicationId.HasValue);

        [DisplayName("市集建立時間")]
        public DateTime CreatedTime
        {
            get { return _market.CreatedTime; }
            set { _market.CreatedTime = value; }
        }

        [DisplayName("市集最後更新時間")]
        public DateTime? UpdatedTime
        {
            get { return _market.UpdatedTime; }
            set { _market.UpdatedTime = value; }
        }

        public IFormFile? PosterFile { get; set; }
        public IFormFile? BoothLayoutFile { get; set; }
    }

    public class CMarketBoothDetail
    {
        public string BoothNumber { get; set; } = "";

        public int? VendorApplicationId { get; set; }

        public string? VendorName { get; set; }
    }

}
