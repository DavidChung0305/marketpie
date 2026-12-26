namespace prjMarketPie.DTO
{
    // 一份文件的狀態：「我的文件」、報名頁、主辦方讀文件共用同一個格式
    public class DocumentStatusDTO
    {
        public int DocumentTypeId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        // 要填字號／保單號碼
        public bool NeedNumber { get; set; }

        // 要填有效期限
        public bool NeedExpiry { get; set; }

        // true 必附（缺少就不能報名）／false 選附
        public bool IsRequired { get; set; }

        // 哪些分類需要這份文件
        public List<string> Categories { get; set; } = new();

        // missing 未上傳 / uploaded 已上傳 / expired 已過期（等同未上傳）
        public string Status { get; set; } = null!;

        public string? DocumentNo { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? UploadedTime { get; set; }

        // 上傳時的原始檔名，只用來顯示
        public string? FileName { get; set; }

        // image / pdf；沒有檔案時是 null
        public string? FileType { get; set; }

        // 讀取檔案的 API 網址（會檢查權限），前端不自己組網址
        public string? FileUrl { get; set; }
    }
}
