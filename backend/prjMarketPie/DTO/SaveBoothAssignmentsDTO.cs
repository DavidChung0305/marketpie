using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    public class SaveBoothAssignmentsDTO
    {
        [Required(ErrorMessage = "請提供攤位安排資料")]
        public List<SaveBoothAssignmentItemDTO> Assignments { get; set; } = null!;
    }

    public class SaveBoothAssignmentItemDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "攤位 ID 不正確")]
        public int MarketBoothId { get; set; }

        public int? VendorApplicationId { get; set; }
    }
}