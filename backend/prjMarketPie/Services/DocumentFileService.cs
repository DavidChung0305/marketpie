namespace prjMarketPie.Services
{
    // 攤商文件檔案：存在 ContentRoot/App_Data/vendor-documents/{vendorId}/，不放 wwwroot，
    // 只能透過檢查權限的 API 讀取；資料庫存「{vendorId}/{檔名}」
    public class DocumentFileService
    {
        public const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };

        private readonly string _root;

        public DocumentFileService(IWebHostEnvironment env)
        {
            _root = Path.Combine(env.ContentRootPath, "App_Data", "vendor-documents");
        }

        // 檢查檔案；通過回傳 null，否則回傳錯誤訊息
        public async Task<string?> ValidateAsync(IFormFile file)
        {
            if (file.Length == 0)
                return "請選擇要上傳的檔案";
            if (file.Length > MaxFileSize)
                return "檔案不可超過 5MB";
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return "只接受 jpg、png、webp、pdf 格式的檔案";
            if (!await HasValidSignatureAsync(file, extension))
                return "檔案內容和副檔名不符";
            return null;
        }

        // 存檔並回傳存在資料庫的路徑，檔名由後端產生，不使用原始檔名
        public async Task<string> SaveAsync(IFormFile file, int vendorId)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jpeg")
                extension = ".jpg";
            string fileName = Guid.NewGuid().ToString("N") + extension;

            string folder = Path.Combine(_root, vendorId.ToString());
            Directory.CreateDirectory(folder);

            using (FileStream stream = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }
            return $"{vendorId}/{fileName}";
        }

        // 檔案的實體路徑；不是這個攤商的檔案、檔案不存在都回 null
        public string? GetPath(string? key, int vendorId)
        {
            if (!IsOwnKey(key, vendorId))
                return null;
            // 只取檔名，避免路徑裡的 ../ 跑到其他資料夾
            string path = Path.Combine(_root, vendorId.ToString(), Path.GetFileName(key!));
            return File.Exists(path) ? path : null;
        }

        // 複製一份同一個攤商的檔案（報名快照用），回傳新檔案的路徑；原檔不存在回 null
        public string? Copy(string? key, int vendorId)
        {
            string? source = GetPath(key, vendorId);
            if (source == null)
                return null;
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(source);
            File.Copy(source, Path.Combine(_root, vendorId.ToString(), fileName));
            return $"{vendorId}/{fileName}";
        }

        public void Delete(string? key, int vendorId)
        {
            string? path = GetPath(key, vendorId);
            if (path != null)
                File.Delete(path);
        }

        // image / pdf；沒有檔案時回 null
        public static string? GetFileType(string? key)
        {
            if (string.IsNullOrEmpty(key))
                return null;
            return Path.GetExtension(key).ToLowerInvariant() == ".pdf" ? "pdf" : "image";
        }

        public static string GetContentType(string path)
        {
            return Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };
        }

        // 種子資料的舊路徑（例如 /docs/test/...）不是這裡存的檔案，一律當作找不到
        private static bool IsOwnKey(string? key, int vendorId)
        {
            return !string.IsNullOrEmpty(key) && key.StartsWith($"{vendorId}/");
        }

        // 讀檔頭確認真的是 jpg / png / webp / pdf，不只看副檔名
        private static async Task<bool> HasValidSignatureAsync(IFormFile file, string extension)
        {
            byte[] header = new byte[12];
            int read;
            using (Stream stream = file.OpenReadStream())
            {
                read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            }
            if (read < 5)
                return false;

            return extension switch
            {
                ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
                ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
                ".webp" => read >= 12 && header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                    && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P',
                ".pdf" => header[0] == '%' && header[1] == 'P' && header[2] == 'D' && header[3] == 'F' && header[4] == '-',
                _ => false
            };
        }
    }
}
