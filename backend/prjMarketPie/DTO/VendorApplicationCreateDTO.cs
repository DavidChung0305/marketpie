using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // POST /api/applications：攤商報名市集
    // 「需要用電時必填用電說明」和報名條件由 VendorApplicationService 檢查；「我已閱讀招募條件」只在前台檢查
    public class VendorApplicationCreateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "請選擇要報名的市集")]
        public int MarketId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "請選擇報名分類")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "請輸入商品說明")]
        [StringLength(500, ErrorMessage = "商品說明不可超過500個字")]
        public string ProductDescription { get; set; } = null!;

        public bool NeedElectricity { get; set; }

        [StringLength(300, ErrorMessage = "用電說明不可超過300個字")]
        public string? ElectricityNote { get; set; }

        [StringLength(300, ErrorMessage = "特殊需求不可超過300個字")]
        public string? SpecialRequest { get; set; }
    }
}
