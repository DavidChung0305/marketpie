using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 攤商法規文件：一種文件一筆資料，上傳一次所有市集通用
    // 應附哪些文件由分類決定（CategoryRequiredDocuments）
    public class VendorDocumentService
    {
        private readonly MarketpiedbContext _context;
        private readonly DocumentFileService _fileService;

        public VendorDocumentService(MarketpiedbContext context, DocumentFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // 攤商自己讀檔案的網址
        public static string VendorFileUrl(int documentTypeId)
        {
            return $"/api/vendor/documents/{documentTypeId}/file";
        }

        public Task<DocumentType?> GetDocumentTypeAsync(int documentTypeId)
        {
            return _context.DocumentTypes.FirstOrDefaultAsync(t => t.DocumentTypeId == documentTypeId && t.IsActive);
        }

        // 「我的文件」：我的攤位分類需要的文件，加上已上傳但目前分類不需要的文件
        public async Task<List<DocumentStatusDTO>> GetMyDocumentsAsync(int vendorId)
        {
            List<int> categoryIds = await _context.VendorCategories
                .Where(c => c.VendorId == vendorId)
                .Select(c => c.CategoryId)
                .ToListAsync();
            List<Requirement> requirements = await GetRequirementsAsync(categoryIds);
            Dictionary<int, VendorDocument> documents = await GetVendorDocumentsAsync(vendorId);

            HashSet<int> typeIds = requirements.Select(r => r.DocumentTypeId)
                .Concat(documents.Keys)
                .ToHashSet();
            List<DocumentType> types = await _context.DocumentTypes
                .Where(t => t.IsActive && typeIds.Contains(t.DocumentTypeId))
                .OrderBy(t => t.SortOrder)
                .ToListAsync();

            return types.Select(t =>
            {
                List<Requirement> needs = requirements.Where(r => r.DocumentTypeId == t.DocumentTypeId).ToList();
                return ToStatus(t, documents.GetValueOrDefault(t.DocumentTypeId),
                    needs.Any(r => r.IsRequired),
                    needs.Select(r => r.CategoryName).ToList(),
                    VendorFileUrl);
            }).ToList();
        }

        // 依分類列出應附文件與狀態，每個分類各自一份清單（報名頁、主辦方讀文件用）
        public async Task<Dictionary<int, List<DocumentStatusDTO>>> GetByCategoryAsync(
            int vendorId, IEnumerable<int> categoryIds, Func<int, string> fileUrl)
        {
            List<int> ids = categoryIds.Distinct().ToList();
            List<Requirement> requirements = await GetRequirementsAsync(ids);
            Dictionary<int, VendorDocument> documents = await GetVendorDocumentsAsync(vendorId);
            List<int> typeIds = requirements.Select(r => r.DocumentTypeId).Distinct().ToList();
            Dictionary<int, DocumentType> types = await _context.DocumentTypes
                .Where(t => typeIds.Contains(t.DocumentTypeId))
                .ToDictionaryAsync(t => t.DocumentTypeId);

            return ids.ToDictionary(
                categoryId => categoryId,
                categoryId => requirements
                    .Where(r => r.CategoryId == categoryId)
                    .Select(r => types[r.DocumentTypeId])
                    .OrderBy(t => t.SortOrder)
                    .Select(t =>
                    {
                        Requirement need = requirements.First(r => r.CategoryId == categoryId && r.DocumentTypeId == t.DocumentTypeId);
                        return ToStatus(t, documents.GetValueOrDefault(t.DocumentTypeId),
                            need.IsRequired, new List<string> { need.CategoryName }, fileUrl);
                    })
                    .ToList());
        }

        // 上傳或更新；回傳欄位錯誤，沒有錯誤時回傳空的 Dictionary
        public async Task<Dictionary<string, string[]>> SaveAsync(int vendorId, DocumentType type, VendorDocumentUploadDTO dto)
        {
            Dictionary<string, string[]> errors = new Dictionary<string, string[]>();
            VendorDocument? document = await _context.VendorDocuments
                .FirstOrDefaultAsync(d => d.VendorId == vendorId && d.DocumentTypeId == type.DocumentTypeId);

            if (dto.File != null)
            {
                string? fileError = await _fileService.ValidateAsync(dto.File);
                if (fileError != null)
                    errors["file"] = new[] { fileError };
            }
            else if (_fileService.GetPath(document?.DocumentPicture, vendorId) == null)
            {
                errors["file"] = new[] { "請選擇要上傳的檔案" };
            }

            string? documentNo = string.IsNullOrWhiteSpace(dto.DocumentNo) ? null : dto.DocumentNo.Trim();
            if (type.NeedNumber && documentNo == null)
                errors["documentNo"] = new[] { "請輸入字號" };

            DateTime? expiryDate = dto.ExpiryDate?.Date;
            if (type.NeedExpiry && expiryDate == null)
                errors["expiryDate"] = new[] { "請輸入有效期限" };
            else if (expiryDate != null && expiryDate < TaiwanTime.Today)
                errors["expiryDate"] = new[] { "文件已過期，請上傳有效期限內的文件" };

            if (errors.Count > 0)
                return errors;

            if (document == null)
            {
                document = new VendorDocument
                {
                    VendorId = vendorId,
                    DocumentTypeId = type.DocumentTypeId,
                    VerificationStatus = 0
                };
                _context.VendorDocuments.Add(document);
            }
            // 舊的文字欄位 DocumentType 是 NOT NULL，填文件類型名稱
            document.DocumentType = type.DocumentName;
            document.DocumentNo = type.NeedNumber ? documentNo : null;
            document.ExpiryDate = type.NeedExpiry ? expiryDate : null;

            string? oldFile = null;
            if (dto.File != null)
            {
                oldFile = document.DocumentPicture;
                document.DocumentPicture = await _fileService.SaveAsync(dto.File, vendorId);
                document.DocumentName = TrimFileName(dto.File.FileName);
                document.CreatedTime = TaiwanTime.Now;
            }

            await _context.SaveChangesAsync();
            // 資料庫存好之後才刪舊檔，存檔失敗時舊檔還在
            if (oldFile != null)
                _fileService.Delete(oldFile, vendorId);
            return errors;
        }

        // 找不到這份文件回 false
        public async Task<bool> DeleteAsync(int vendorId, int documentTypeId)
        {
            VendorDocument? document = await _context.VendorDocuments
                .FirstOrDefaultAsync(d => d.VendorId == vendorId && d.DocumentTypeId == documentTypeId);
            if (document == null)
                return false;

            _context.VendorDocuments.Remove(document);
            await _context.SaveChangesAsync();
            _fileService.Delete(document.DocumentPicture, vendorId);
            return true;
        }

        // 檔案的實體路徑；沒有上傳或檔案不存在回 null
        public async Task<string?> GetFilePathAsync(int vendorId, int documentTypeId)
        {
            string? key = await _context.VendorDocuments
                .Where(d => d.VendorId == vendorId && d.DocumentTypeId == documentTypeId)
                .Select(d => d.DocumentPicture)
                .FirstOrDefaultAsync();
            return _fileService.GetPath(key, vendorId);
        }

        // 主辦方讀檔案的網址
        public static string OrganizerFileUrl(int applicationId, int documentTypeId)
        {
            return $"/api/organizer/applications/{applicationId}/documents/{documentTypeId}/file";
        }

        // 主辦方：這筆報名的分類應附的文件；不是自己市集的報名回 null
        public async Task<List<DocumentStatusDTO>?> GetForOrganizerAsync(int accountId, int applicationId)
        {
            VendorApplication? application = await GetOrganizerApplicationAsync(accountId, applicationId);
            if (application == null)
                return null;

            // 以送出報名當下的文件為準，攤商之後更新文件不影響
            ApplicationSnapshotDTO? snapshot = ApplicationSnapshotService.ToDto(application.SubmittedSnapshot,
                documentTypeId => OrganizerFileUrl(applicationId, documentTypeId));
            if (snapshot != null)
                return snapshot.Documents;

            // 還沒補建快照的舊報名（網站啟動時會補）才讀目前的文件
            Dictionary<int, List<DocumentStatusDTO>> documents = await GetByCategoryAsync(
                application.VendorId, new[] { application.CategoryId },
                documentTypeId => OrganizerFileUrl(applicationId, documentTypeId));
            return documents[application.CategoryId];
        }

        // 主辦方：只能讀這筆報名的分類應附的文件，其他文件一律當作找不到
        public async Task<string?> GetFilePathForOrganizerAsync(int accountId, int applicationId, int documentTypeId)
        {
            VendorApplication? application = await GetOrganizerApplicationAsync(accountId, applicationId);
            if (application == null)
                return null;

            if (application.SubmittedSnapshot != null)
                return _fileService.GetPath(
                    ApplicationSnapshotService.GetFileKey(application.SubmittedSnapshot, documentTypeId),
                    application.VendorId);

            bool needed = await _context.CategoryRequiredDocuments
                .AnyAsync(r => r.CategoryId == application.CategoryId && r.DocumentTypeId == documentTypeId);
            return needed ? await GetFilePathAsync(application.VendorId, documentTypeId) : null;
        }

        // 報名所屬市集的主辦方是目前登入者，才找得到
        private Task<VendorApplication?> GetOrganizerApplicationAsync(int accountId, int applicationId)
        {
            return (from a in _context.VendorApplications
                    join m in _context.Markets on a.MarketId equals m.MarketId
                    join o in _context.Organizers on m.OrganizerId equals o.OrganizerId
                    where a.VendorApplicationId == applicationId && o.AccountId == accountId
                    select a).FirstOrDefaultAsync();
        }

        private Task<List<Requirement>> GetRequirementsAsync(List<int> categoryIds)
        {
            return (from r in _context.CategoryRequiredDocuments
                    join c in _context.Categories on r.CategoryId equals c.CategoryId
                    join t in _context.DocumentTypes on r.DocumentTypeId equals t.DocumentTypeId
                    where categoryIds.Contains(r.CategoryId) && c.IsActive && t.IsActive
                    select new Requirement
                    {
                        CategoryId = r.CategoryId,
                        CategoryName = c.CategoryName,
                        DocumentTypeId = r.DocumentTypeId,
                        IsRequired = r.IsRequired
                    }).ToListAsync();
        }

        private Task<Dictionary<int, VendorDocument>> GetVendorDocumentsAsync(int vendorId)
        {
            return _context.VendorDocuments
                .Where(d => d.VendorId == vendorId && d.DocumentTypeId != null)
                .ToDictionaryAsync(d => d.DocumentTypeId!.Value);
        }

        private static DocumentStatusDTO ToStatus(DocumentType type, VendorDocument? document,
            bool isRequired, List<string> categories, Func<int, string> fileUrl)
        {
            bool hasFile = !string.IsNullOrEmpty(document?.DocumentPicture);
            // 有 ExpiryDate 且早於今天，視為已過期，等同沒有上傳
            string status = !hasFile ? "missing"
                : document!.ExpiryDate != null && document.ExpiryDate.Value.Date < TaiwanTime.Today ? "expired"
                : "uploaded";

            return new DocumentStatusDTO
            {
                DocumentTypeId = type.DocumentTypeId,
                Name = type.DocumentName,
                Description = type.Description,
                NeedNumber = type.NeedNumber,
                NeedExpiry = type.NeedExpiry,
                IsRequired = isRequired,
                Categories = categories,
                Status = status,
                DocumentNo = document?.DocumentNo,
                ExpiryDate = document?.ExpiryDate,
                UploadedTime = hasFile ? document!.CreatedTime : null,
                FileName = hasFile ? document!.DocumentName : null,
                FileType = DocumentFileService.GetFileType(document?.DocumentPicture),
                FileUrl = hasFile ? fileUrl(type.DocumentTypeId) : null
            };
        }

        // DocumentName 最多 50 字；太長就截掉主檔名，保留副檔名
        private static string TrimFileName(string fileName)
        {
            string name = Path.GetFileName(fileName);
            if (name.Length <= 50)
                return name;
            string extension = Path.GetExtension(name);
            return Path.GetFileNameWithoutExtension(name).Substring(0, 50 - extension.Length) + extension;
        }

        private class Requirement
        {
            public int CategoryId { get; set; }

            public string CategoryName { get; set; } = null!;

            public int DocumentTypeId { get; set; }

            public bool IsRequired { get; set; }
        }
    }
}
