namespace prjMarketPie.Services
{
    // 攤商圖片：檔案存在 wwwroot/uploads/vendors/{vendorId}/，資料庫只存網址
    public class ImageUploadService
    {
        public const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ImageUploadService> _logger;

        public ImageUploadService(IWebHostEnvironment env, ILogger<ImageUploadService> logger)
        {
            _env = env;
            _logger = logger;
        }

        // 這個攤商上傳的圖片網址前綴
        public static string GetVendorUrlPrefix(int vendorId)
        {
            return $"/uploads/vendors/{vendorId}/";
        }

        // 主辦方上傳圖片網址前綴
        public static string GetOrganizerUrlPrefix(int organizerId)
        {
            return $"/uploads/organizers/{organizerId}/";
        }

        // 檢查檔案；通過回傳 null，否則回傳錯誤訊息
        public async Task<string?> ValidateAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return "請選擇要上傳的圖片";
            if (file.Length > MaxFileSize)
                return "圖片不可超過 5MB";
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return "只接受 jpg、png、webp 格式的圖片";
            if (!await HasImageSignatureAsync(file))
                return "檔案內容不是有效的圖片";
            return null;
        }

        // 存檔並回傳網址，檔名由後端產生，不使用原始檔名
        public async Task<string> SaveAsync(IFormFile file, int vendorId)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jpeg")
                extension = ".jpg";
            string fileName = Guid.NewGuid().ToString("N") + extension;

            string folder = Path.Combine(_env.WebRootPath, "uploads", "vendors", vendorId.ToString());
            Directory.CreateDirectory(folder);

            using (FileStream stream = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }
            return GetVendorUrlPrefix(vendorId) + fileName;
        }

        // 儲存主辦方圖片，回傳圖片網址
        public async Task<string> SaveOrganizerImageAsync(
            IFormFile file,
            int organizerId)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension == ".jpeg")
                extension = ".jpg";

            string fileName = Guid.NewGuid().ToString("N") + extension;

            string webRoot = _env.WebRootPath
                ?? Path.Combine(_env.ContentRootPath, "wwwroot");

            string folder = Path.Combine(
                webRoot,
                "uploads",
                "organizers",
                organizerId.ToString()
            );

            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, fileName);

            await using (FileStream stream = new FileStream(
                filePath,
                FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return GetOrganizerUrlPrefix(organizerId) + fileName;
        }

        // 刪除這個攤商自己上傳的圖片；其他來源的網址一律不動
        public void Delete(string? url, int vendorId)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith(GetVendorUrlPrefix(vendorId)))
                return;
            // 只取檔名，避免網址裡的 ../ 跑到其他資料夾
            string fileName = Path.GetFileName(url);
            string path = Path.Combine(_env.WebRootPath, "uploads", "vendors", vendorId.ToString(), fileName);
            if (File.Exists(path))
                File.Delete(path);
        }

        public string? Copy(string? url, int vendorId)
        {
            if(string.IsNullOrEmpty(url) || !url.StartsWith(GetVendorUrlPrefix(vendorId)))
                return url;
            string fileName = Path.GetFileName(url);
            string sourcePath = Path.Combine(_env.WebRootPath, "uploads", "vendors", vendorId.ToString(), fileName);
            if(!File.Exists(sourcePath))
                return null;
            string newFileName = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
            File.Copy(sourcePath, Path.Combine(_env.WebRootPath, "uploads", "vendors", vendorId.ToString(), newFileName));
            return GetVendorUrlPrefix(vendorId) + newFileName;
        }

        // 讀檔頭確認真的是 jpg / png / webp，不只看副檔名
        private static async Task<bool> HasImageSignatureAsync(IFormFile file)
        {
            byte[] header = new byte[12];
            int read;
            using (Stream stream = file.OpenReadStream())
            {
                read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            }
            if (read < header.Length)
                return false;

            bool isJpg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            bool isWebp = header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';
            return isJpg || isPng || isWebp;
        }

        // 以下是共用方法
        // 圖片上傳(依照指定的資料夾及身分 ID 儲存)
        public async Task<string> SaveImageAsync(
             IFormFile file,
             string folderName,
             int ownerId)
        {
            // 只允許指定的身分資料夾
            if (folderName != "organizers" && folderName != "vendors" && folderName != "members")
                throw new ArgumentException("不支援的圖片資料夾");
            if (ownerId <= 0)
                throw new ArgumentException("身分 ID 不正確");
            // 驗證圖片格式、大小及檔案內容
            string? error = await ValidateAsync(file);
            if (error != null)
                throw new ArgumentException(error);
            // 取得副檔名
            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();
            if (extension == ".jpeg")
                extension = ".jpg";
            // 使用 GUID 避免檔名重複
            string fileName = Guid.NewGuid().ToString("N") + extension;
            // 取得網站根目錄
            string webRoot = _env.WebRootPath
                ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            // 建立圖片儲存資料夾
            string folder = Path.Combine(
                webRoot,
                "uploads",
                folderName,
                ownerId.ToString());
            Directory.CreateDirectory(folder);
            // 建立完整檔案路徑
            string filePath = Path.Combine(folder, fileName);
            // 儲存圖片
            try
            {
                await using FileStream stream = new FileStream(
                    filePath,
                    FileMode.CreateNew);
                await file.CopyToAsync(stream);
            }
            catch
            {
                try
                {   // 寫入失敗時，清除可能產生的不完整檔案
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                }
                catch (IOException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "圖片上傳失敗後，清理檔案時發生 IO 錯誤：{FilePath}",
                        filePath);
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "圖片上傳失敗後，清理檔案時權限不足：{FilePath}",
                        filePath);
                }
                throw;
            }
            // 回傳圖片網址供資料庫儲存
            return $"/uploads/{folderName}/{ownerId}/{fileName}";
        }

        // 刪除指定圖片
        public void DeleteImage(
            string? imageUrl,
            string folderName,
            int ownerId)
        {
            // 沒有圖片網址就不處理
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;
            // 限制允許操作的資料夾
            if (folderName != "organizers" && folderName != "vendors" && folderName != "members")
                throw new ArgumentException("不支援的圖片資料夾");
            if (ownerId <= 0)
                throw new ArgumentException("身分 ID 不正確");
            // 建立該身分允許刪除的網址前綴
            string urlPrefix =
                $"/uploads/{folderName}/{ownerId}/";
            // 只能刪除該身分、該 ID 所屬的圖片
            if (!imageUrl.StartsWith(
                urlPrefix,
                StringComparison.Ordinal))
            {
                return;
            }
            // 取得網址中的檔案名稱
            string fileName = Path.GetFileName(imageUrl);
            // 避免空檔名或不合法的檔名
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName == "." ||
                fileName == "..")
            {
                return;
            }
            // 必須是該資料夾底下的直接檔案
            if (!string.Equals(
                imageUrl,
                urlPrefix + fileName,
                StringComparison.Ordinal))
            {
                return;
            }
            // 取得網站根目錄
            string webRoot = _env.WebRootPath
                ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            // 建立圖片實體路徑
            string filePath = Path.Combine(
                webRoot,
                "uploads",
                folderName,
                ownerId.ToString(),
                fileName);
            // 圖片存在才刪除
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
