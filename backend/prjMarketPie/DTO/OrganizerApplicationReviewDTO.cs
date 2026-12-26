
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class OrganizerApplicationReviewDTO
    {
        [Range(1, 2, ErrorMessage = "審核狀態只能是通過或不通過")]
        public int ReviewStatus { get; set; }

        [StringLength(200, ErrorMessage = "審核備註不可超過 200 字")]
        public string? ReviewNote { get; set; }
    }
}
