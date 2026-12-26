using System.ComponentModel.DataAnnotations;
namespace prjMarketPie.Models
{
    public class SystemAnnouncement
    {
        [Key]
        public int AnnouncementId { get; set; }
        public string Content { get; set; } = null!;
        public string TargetType { get; set; } = "None";
        public int? TargetId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedTime { get; set; }
        public int? CreatedStaffId { get; set; }
    }
}
