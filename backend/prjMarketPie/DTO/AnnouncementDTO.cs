using System;
using System.ComponentModel.DataAnnotations;
namespace prjMarketPie.DTO
{
    // 前台 API 專用 DTO
    public class FrontAnnouncementDTO
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string TargetType { get; set; } = "None";
        public string? TargetPath { get; set; } // 組好的前端安全跳轉路徑，如 /market/5
    }

    // 後台管理新增/編輯使用的 ViewModel
    public class AdminAnnouncementCreateVM
    {
        [Required(ErrorMessage = "請輸入公告內容")]
        [StringLength(200, ErrorMessage = "公告內容不可超過 200 字")]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string TargetType { get; set; } = "None"; // "None", "Market", "Brand"

        public int? TargetId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }

    // 後台下拉選單項目模型
    public class SelectOptionDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
