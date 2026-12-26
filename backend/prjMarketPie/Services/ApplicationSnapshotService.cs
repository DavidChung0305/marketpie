using prjMarketPie.Helpers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 報名快照：送出報名當下的攤位資料、照片、商品與文件，存成 JSON 在 VendorApplications.SubmittedSnapshot
    // 照片、商品圖片和文件更新時舊檔會刪，所以送出時另外複製一份
    public class ApplicationSnapshotService
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private readonly MarketpiedbContext _context;
        private readonly VendorDocumentService _documentService;
        private readonly DocumentFileService _fileService;
        private readonly ILogger<ApplicationSnapshotService> _logger;

        private readonly ImageUploadService _imageUploadService;

        public ApplicationSnapshotService(MarketpiedbContext context, VendorDocumentService documentService,
            DocumentFileService fileService, ILogger<ApplicationSnapshotService> logger, ImageUploadService imageUploadService)
        {
            _context = context;
            _documentService = documentService;
            _fileService = fileService;
            _logger = logger;
            _imageUploadService = imageUploadService;
        }

        // 建立快照；documents 是這次報名分類應附的文件與狀態（報名頁算好的那份），已上傳的檔案會複製一份
        public async Task<string> CreateAsync(Vendor vendor, List<DocumentStatusDTO> documents)
        {
            StoredSnapshot snapshot = new StoredSnapshot
            {
                Brand = vendor.VendorName,
                Owner = vendor.ContactName,
                Phone = vendor.ContactPhone,
                Email = vendor.Email,
                Description = vendor.Description,
                Web = vendor.VendorWeb,
                Logo = vendor.LogoImage,
                Photos = await _context.VendorImages
                    .Where(i => i.VendorId == vendor.VendorId)
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.ImageUrl)
                    .ToListAsync(),
                Products = await _context.VendorProducts
                    .Where(p => p.VendorId == vendor.VendorId)
                    .OrderBy(p => p.ProductId)
                    .Select(p => new ApplicationSnapshotProductDTO
                    {
                        Name = p.ProductName,
                        Price = p.UnitPrice,
                        Description = p.ProductDescription,
                        Picture = p.ProductPicture
                    })
                    .ToListAsync(),
                Documents = documents,
                SnapshotTime = TaiwanTime.Now
            };

            if (snapshot.Logo != null)
                snapshot.Logo = CopyImage(snapshot, snapshot.Logo, vendor.VendorId);

            foreach (ApplicationSnapshotProductDTO product in snapshot.Products)
                product.Picture = CopyImage(snapshot, product.Picture, vendor.VendorId);

            for (int i = 0; i < snapshot.Photos.Count; i++)
                snapshot.Photos[i] = CopyImage(snapshot, snapshot.Photos[i], vendor.VendorId);

            Dictionary<int, string?> keys = await _context.VendorDocuments
                .Where(d => d.VendorId == vendor.VendorId && d.DocumentTypeId != null)
                .ToDictionaryAsync(d => d.DocumentTypeId!.Value, d => d.DocumentPicture);
            foreach (DocumentStatusDTO document in documents)
            {
                // 網址讀取時再依攤商／主辦方產生
                document.FileUrl = null;
                // 過期的文件等同沒有上傳，不複製
                if (document.Status != "uploaded")
                    continue;
                string? copy = _fileService.Copy(keys.GetValueOrDefault(document.DocumentTypeId), vendor.VendorId);
                if (copy != null)
                    snapshot.FileKeys[document.DocumentTypeId] = copy;
            }
            return JsonSerializer.Serialize(snapshot, JsonOptions);
        }

        // 轉成回傳給前台的格式，檔案網址依讀取的人決定；沒有快照回 null
        public static ApplicationSnapshotDTO? ToDto(string? json, Func<int, string> fileUrl)
        {
            StoredSnapshot? snapshot = Parse(json);
            if (snapshot == null)
                return null;
            foreach (DocumentStatusDTO document in snapshot.Documents)
            {
                string? key = snapshot.FileKeys.GetValueOrDefault(document.DocumentTypeId);
                document.FileUrl = key == null ? null : fileUrl(document.DocumentTypeId);
                document.FileType = DocumentFileService.GetFileType(key);
            }
            // 回傳型別是 ApplicationSnapshotDTO，序列化時不會帶出 FileKeys
            return snapshot;
        }

        // 快照裡這份文件的檔案路徑（存在資料庫的格式）；沒有就回 null
        public static string? GetFileKey(string? json, int documentTypeId)
        {
            return Parse(json)?.FileKeys.GetValueOrDefault(documentTypeId);
        }

        // 複製圖片並記下複本的網址；沒有複製時沿用原本的網址
        private string CopyImage(StoredSnapshot snapshot, string url, int vendorId)
        {
            string? copy = _imageUploadService.Copy(url, vendorId);
            if (copy == null || copy == url)
                return url;
            snapshot.CopiedImages.Add(copy);
            return copy;
        }

        // 取消報名、存檔失敗時刪掉複製的文件檔案
        public void DeleteFiles(string? json, int vendorId)
        {
            StoredSnapshot? snapshot = Parse(json);
            if (snapshot == null)
                return;
            foreach (string key in snapshot.FileKeys.Values)
                _fileService.Delete(key, vendorId);

            foreach (string url in snapshot.CopiedImages)
                _imageUploadService.Delete(url, vendorId);
        }

        // 快照功能上線前的報名：用目前的攤位資料補建，網站啟動時執行；已經有快照的不會重做
        public async Task BackfillAsync()
        {
            List<VendorApplication> applications = await _context.VendorApplications
                .Where(a => a.SubmittedSnapshot == null)
                .ToListAsync();
            if (applications.Count == 0)
                return;

            List<int> vendorIds = applications.Select(a => a.VendorId).Distinct().ToList();
            Dictionary<int, Vendor> vendors = await _context.Vendors
                .Where(v => vendorIds.Contains(v.VendorId))
                .ToDictionaryAsync(v => v.VendorId);

            int count = 0;
            foreach (VendorApplication application in applications)
            {
                // 攤商已不存在的報名就不補
                if (!vendors.TryGetValue(application.VendorId, out Vendor? vendor))
                    continue;
                Dictionary<int, List<DocumentStatusDTO>> documents = await _documentService.GetByCategoryAsync(
                    vendor.VendorId, new[] { application.CategoryId }, VendorDocumentService.VendorFileUrl);
                string json = await CreateAsync(vendor, documents[application.CategoryId]);

                StoredSnapshot snapshot = Parse(json)!;
                snapshot.Backfilled = true;
                application.SubmittedSnapshot = JsonSerializer.Serialize(snapshot, JsonOptions);
                count++;
            }
            await _context.SaveChangesAsync();
            _logger.LogInformation("已補建 {Count} 筆報名快照", count);
        }

        private static StoredSnapshot? Parse(string? json)
        {
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<StoredSnapshot>(json, JsonOptions);
        }

        // 存在資料庫的格式：多記文件複製後的檔案路徑（文件類型 ID → 路徑），不回傳給前台
        private class StoredSnapshot : ApplicationSnapshotDTO
        {
            public Dictionary<int, string> FileKeys { get; set; } = new();
            public List<string> CopiedImages { get; set; } = new();
        }
    }
}
