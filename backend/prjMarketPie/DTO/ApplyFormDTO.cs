namespace prjMarketPie.DTO
{
    // GET /api/applications/form/{marketId}：攤商報名頁需要的資料
    public class ApplyFormDTO
    {
        public ApplyFormMarketDTO Market { get; set; } = null!;

        // 這場市集招募的所有分類名稱；可選分類是空的時候用來提示
        public List<string> MarketCategoryNames { get; set; } = new();

        // 可選的分類：我的攤位分類 ∩ 市集招募分類，每個分類附自己的應附文件
        public List<ApplyFormCategoryDTO> Categories { get; set; } = new();

        // 沒有 blockers 且至少有一個分類可以報名
        public bool CanApply { get; set; }

        // 不能報名的原因
        public List<ApplyBlockerDTO> Blockers { get; set; } = new();

        // 已經報名過時，給前端連到報名詳情
        public int? ExistingApplicationId { get; set; }
    }

    public class ApplyFormMarketDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string City { get; set; } = null!;

        public string Address { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime ApplicationStartDate { get; set; }

        // 報名到這一天結束為止
        public DateTime ApplicationEndDate { get; set; }

        public decimal BoothFee { get; set; }

        public int BoothLimit { get; set; }

        // 攤位數 − 已通過的報名數
        public int RemainingBooths { get; set; }

        public string? PosterUrl { get; set; }

        public string RecruitmentRequirements { get; set; } = null!;
    }

    public class ApplyFormCategoryDTO
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public string? CategoryGroup { get; set; }

        public List<DocumentStatusDTO> Documents { get; set; } = new();

        // false：有必附文件缺少或已過期
        public bool CanApply { get; set; }
    }

    // 不能報名的原因；POST /api/applications 回 409 時的 code 也用同一組
    public class ApplyBlockerDTO
    {
        // notInPeriod / marketUnavailable / alreadyApplied / full / stallIncomplete / noMatchingCategory
        // （POST 另外有 documentMissing）
        public string Code { get; set; } = null!;

        public string Message { get; set; } = null!;
    }
}
