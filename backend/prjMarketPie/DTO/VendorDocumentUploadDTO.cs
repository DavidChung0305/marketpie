using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // PUT /api/vendor/documents/{documentTypeId}（multipart/form-data）：上傳或更新一份文件
    // 字號、期限是否必填依文件類型而定，由 VendorDocumentService 檢查
    public class VendorDocumentUploadDTO
    {
        // 第一次上傳必填；之後只改字號或期限時可以不附
        public IFormFile? File { get; set; }

        [StringLength(50, ErrorMessage = "字號不可超過50個字")]
        public string? DocumentNo { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
