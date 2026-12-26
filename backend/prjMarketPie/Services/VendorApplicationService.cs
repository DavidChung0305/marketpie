using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 攤商自己的市集報名：只能看到、取消自己的報名
    public class VendorApplicationService
    {
        private readonly MarketpiedbContext _context;
        private readonly VendorDocumentService _documentService;
        private readonly ApplicationSnapshotService _snapshotService;
        private readonly DocumentFileService _fileService;
        private readonly NotificationService _notificationService;

        public VendorApplicationService(MarketpiedbContext context, VendorDocumentService documentService,
            ApplicationSnapshotService snapshotService, DocumentFileService fileService, NotificationService notificationService)
        {
            _context = context;
            _documentService = documentService;
            _snapshotService = snapshotService;
            _fileService = fileService;
            _notificationService = notificationService;
        }

        // 占用攤位名額的報名：審核通過（ReviewStatus 1）且沒有退款（Payments.PaymentStatus 2）；
        // 逾期未繳費（ReviewStatus 3）、已退款都不占名額。報名頁與公開市集的剩餘名額共用
        public static IQueryable<VendorApplication> OccupyingBooths(MarketpiedbContext context)
        {
            return context.VendorApplications.Where(a => a.ReviewStatus == 1
                && !context.Payments.Any(p => p.PaymentId == a.PaymentId && p.PaymentStatus == 2));
        }

        // 報名頁資料；市集不存在或從未審核通過回 null（不公開的市集當作找不到）
        public async Task<ApplyFormDTO?> GetFormAsync(Vendor vendor, int marketId)
        {
            Market? market = await _context.Markets
    .FirstOrDefaultAsync(m => m.MarketId == marketId && m.ReviewStatus == 3);

            if (market == null)
                return null;

            // 草稿允許欄位為 NULL，但報名頁必須有完整資料
            if (market.StartDate == null ||
                market.EndDate == null ||
                market.ApplicationStartDate == null ||
                market.ApplicationEndDate == null ||
                market.BoothFee == null ||
                market.BoothLimit == null ||
                market.BoothLimit <= 0)
            {
                return null;
            }

            ApplyFormDTO form = new ApplyFormDTO();
            int approvedCount = await OccupyingBooths(_context)
                .CountAsync(a => a.MarketId == marketId);
            form.Market = new ApplyFormMarketDTO
            {
                Id = market.MarketId,
                Name = market.MarketName,
                City = market.City,
                Address = market.City + market.District + market.Address,

                StartDate = market.StartDate.Value,
                EndDate = market.EndDate.Value,
                ApplicationStartDate = market.ApplicationStartDate.Value,
                ApplicationEndDate = market.ApplicationEndDate.Value,

                BoothFee = market.BoothFee.Value,
                BoothLimit = market.BoothLimit.Value,
                RemainingBooths = Math.Max(0, market.BoothLimit.Value - approvedCount),

                PosterUrl = market.PosterUrl,
                RecruitmentRequirements = market.RecruitmentRequirements
            };

            // Markets.Status：1 已上架
            if (market.Status != 1)
                AddBlocker(form, "marketUnavailable", "這場市集目前沒有開放報名");

            // 報名期間：開始日 00:00 起，到截止日當天結束
            DateTime now = TaiwanTime.Now;
            if (now < market.ApplicationStartDate.Value.Date)
                AddBlocker(form, "notInPeriod", $"報名尚未開始，{market.ApplicationStartDate:yyyy/MM/dd} 開放報名");
            else if (now >= market.ApplicationEndDate.Value.Date.AddDays(1))
                AddBlocker(form, "notInPeriod", "報名已截止");

            form.ExistingApplicationId = await _context.VendorApplications
                // 逾期未繳費的報名已失效，可以重新報名；未通過的不行
                .Where(a => a.MarketId == marketId && a.VendorId == vendor.VendorId
                    && a.ReviewStatus != PaymentDeadlineService.ReviewStatusExpired)
                .Select(a => (int?)a.VendorApplicationId)
                .FirstOrDefaultAsync();
            if (form.ExistingApplicationId != null)
                AddBlocker(form, "alreadyApplied", "你已經報名過這場市集");

            if (form.Market.RemainingBooths == 0)
                AddBlocker(form, "full", "攤位已額滿");

            List<string> missing = await GetStallMissingAsync(vendor);
            if (missing.Count > 0)
                AddBlocker(form, "stallIncomplete", "攤位資料不完整：" + string.Join("、", missing));

            List<Category> marketCategories = await (
                from mc in _context.MarketCategories
                join c in _context.Categories on mc.CategoryId equals c.CategoryId
                where mc.MarketId == marketId && c.IsActive
                orderby c.CategoryId
                select c).ToListAsync();
            form.MarketCategoryNames = marketCategories.Select(c => c.CategoryName).ToList();

            List<int> vendorCategoryIds = await _context.VendorCategories
                .Where(c => c.VendorId == vendor.VendorId)
                .Select(c => c.CategoryId)
                .ToListAsync();
            List<Category> options = marketCategories.Where(c => vendorCategoryIds.Contains(c.CategoryId)).ToList();
            if (options.Count == 0)
                AddBlocker(form, "noMatchingCategory", "你的攤位分類都不在這場市集的招募分類中");

            Dictionary<int, List<DocumentStatusDTO>> documents = await _documentService.GetByCategoryAsync(
                vendor.VendorId, options.Select(c => c.CategoryId), VendorDocumentService.VendorFileUrl);
            form.Categories = options.Select(c => new ApplyFormCategoryDTO
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                CategoryGroup = c.CategoryGroup,
                Documents = documents[c.CategoryId],
                // 必附文件缺少或已過期就不能選這個分類
                CanApply = documents[c.CategoryId].All(d => !d.IsRequired || d.Status == "uploaded")
            }).ToList();

            form.CanApply = form.Blockers.Count == 0 && form.Categories.Any(c => c.CanApply);
            return form;
        }

        // 送出報名：後端再檢查一次所有條件
        public async Task<ApplyResult> CreateAsync(Vendor vendor, VendorApplicationCreateDTO dto)
        {
            ApplyFormDTO? form = await GetFormAsync(vendor, dto.MarketId);
            if (form == null)
                return ApplyResult.NotFound("找不到這場市集");
            if (form.Blockers.Count > 0)
                return ApplyResult.Conflict(form.Blockers[0].Code, form.Blockers[0].Message);

            ApplyFormCategoryDTO? category = form.Categories.FirstOrDefault(c => c.CategoryId == dto.CategoryId);
            if (category == null)
                return ApplyResult.Invalid("categoryId", "請從可報名的分類中選擇");
            if (dto.NeedElectricity && string.IsNullOrWhiteSpace(dto.ElectricityNote))
                return ApplyResult.Invalid("electricityNote", "請說明用電需求");
            if (!category.CanApply)
            {
                IEnumerable<string> names = category.Documents
                    .Where(d => d.IsRequired && d.Status != "uploaded")
                    .Select(d => d.Name);
                return ApplyResult.Conflict("documentMissing", "缺少必附文件：" + string.Join("、", names));
            }

            VendorApplication application = new VendorApplication
            {
                MarketId = dto.MarketId,
                VendorId = vendor.VendorId,
                CategoryId = dto.CategoryId,
                ProductDescription = dto.ProductDescription.Trim(),
                NeedElectricity = dto.NeedElectricity,
                ElectricityNote = dto.NeedElectricity ? dto.ElectricityNote!.Trim() : null,
                SpecialRequest = string.IsNullOrWhiteSpace(dto.SpecialRequest) ? null : dto.SpecialRequest.Trim(),
                ReviewStatus = 0,
                IsRead = false,
                CreatedTime = TaiwanTime.Now,
                // 主辦方審核看的是送出當下的攤位資料與文件，之後攤商修改不影響這筆報名
                SubmittedSnapshot = await _snapshotService.CreateAsync(vendor, category.Documents)
            };
            _context.VendorApplications.Add(application);

            // 查詢該市集所屬主辦方的 AccountId，發送新報名小鈴鐺通知
            int? organizerAccountId = await(from m in _context.Markets 
                                            join o in _context.Organizers on m.OrganizerId equals o.OrganizerId
                                            where m.MarketId==dto.MarketId
                                            select(int?)o.AccountId).FirstOrDefaultAsync();

            if(organizerAccountId.HasValue)
            {
                string marketName = form.Market.Name;
                string brandName = vendor.VendorName;
                string title = $"新報名通知：{brandName}報名了「{ marketName}」";
                    string content = $"{brandName}提出了「{ marketName}」的攤位申請，請前往報名管理進行審核。";

                _notificationService.Add(
                    new List<int> { organizerAccountId.Value},
                    NotificationService.TypeNewApplication,
                    vendor.VendorId,
                    dto.MarketId,
                    title,
                    content
                    );
            }

            try
            {
                // ApplicationNo 有唯一索引：同時有人送出撞號時，重新取號再存
                for (int attempt = 1; ; attempt++)
                {
                    application.ApplicationNo = await NextApplicationNoAsync();
                    try
                    {
                        await _context.SaveChangesAsync();
                        return ApplyResult.Success(application.VendorApplicationId);
                    }
                    catch (DbUpdateException) when (attempt < 3)
                    {
                    }
                }
            }
            catch
            {
                // 沒存進資料庫，快照複製的文件檔案也刪掉
                _snapshotService.DeleteFiles(application.SubmittedSnapshot, vendor.VendorId);
                throw;
            }
        }

        // 只有待審核可以取消，取消就刪除這筆報名
        public async Task<ApplyResult> CancelAsync(Vendor vendor, int id)
        {
            VendorApplication? application = await _context.VendorApplications
                .FirstOrDefaultAsync(a => a.VendorApplicationId == id && a.VendorId == vendor.VendorId);
            if (application == null)
                return ApplyResult.NotFound("找不到這筆報名");
            if (application.ReviewStatus != 0)
                return ApplyResult.Conflict("notPending", "主辦方已審核，不能取消報名");

            // 市集結束或下架的報名是歷史紀錄，只能看不能改
            string? state = await Query(vendor)
                .Where(a => a.Id == id)
                .Select(a => a.Market.State)
                .FirstOrDefaultAsync();
            if (state != null && state != "open")
                return ApplyResult.Conflict("marketEnded", "市集已結束，不能取消報名");

            _context.VendorApplications.Remove(application);
            await _context.SaveChangesAsync();
            _snapshotService.DeleteFiles(application.SubmittedSnapshot, vendor.VendorId);
            return ApplyResult.Success(id);
        }

        // 送出報名時附上的文件檔案（快照複製的那份）；找不到報名或沒有這份文件回 null
        public async Task<string?> GetSubmittedFilePathAsync(Vendor vendor, int id, int documentTypeId)
        {
            string? json = await _context.VendorApplications
                .Where(a => a.VendorApplicationId == id && a.VendorId == vendor.VendorId)
                .Select(a => a.SubmittedSnapshot)
                .FirstOrDefaultAsync();
            return _fileService.GetPath(ApplicationSnapshotService.GetFileKey(json, documentTypeId), vendor.VendorId);
        }

        // 攤商讀快照檔案的網址
        public static string SubmittedFileUrl(int applicationId, int documentTypeId)
        {
            return $"/api/applications/{applicationId}/documents/{documentTypeId}/file";
        }

        // 和 VendorStallUpdateDTO 的必填規則一致
        private async Task<List<string>> GetStallMissingAsync(Vendor vendor)
        {
            List<string> missing = new List<string>();
            if (string.IsNullOrWhiteSpace(vendor.VendorName) || string.IsNullOrWhiteSpace(vendor.ContactName))
                missing.Add("品牌名稱與負責人");
            if (string.IsNullOrWhiteSpace(vendor.ContactPhone))
                missing.Add("聯絡電話");
            if (string.IsNullOrWhiteSpace(vendor.Description))
                missing.Add("品牌介紹");
            if (string.IsNullOrWhiteSpace(vendor.LogoImage))
                missing.Add("攤商大頭照");
            if (!await _context.VendorCategories.AnyAsync(c => c.VendorId == vendor.VendorId))
                missing.Add("攤商分類");
            if (await _context.VendorImages.CountAsync(i => i.VendorId == vendor.VendorId) < 3)
                missing.Add("攤位照片至少 3 張");
            if (!await _context.VendorProducts.AnyAsync(p => p.VendorId == vendor.VendorId))
                missing.Add("至少 1 項商品");
            return missing;
        }

        // 報名編號：APP + yyMMdd + 當天 4 位流水號，例如 APP2609070007
        private async Task<string> NextApplicationNoAsync()
        {
            string prefix = "APP" + TaiwanTime.Now.ToString("yyMMdd");
            string? last = await _context.VendorApplications
                .Where(a => a.ApplicationNo.StartsWith(prefix))
                .OrderByDescending(a => a.ApplicationNo)
                .Select(a => a.ApplicationNo)
                .FirstOrDefaultAsync();
            int next = last != null && int.TryParse(last.Substring(prefix.Length), out int number) ? number + 1 : 1;
            return prefix + next.ToString("D4");
        }

        private static void AddBlocker(ApplyFormDTO form, string code, string message)
        {
            form.Blockers.Add(new ApplyBlockerDTO { Code = code, Message = message });
        }

        // 最新的報名排在最前面
        public async Task<List<VendorApplicationDTO>> GetApplicationsAsync(Vendor vendor)
        {
            List<VendorApplicationDTO> list = await Query(vendor)
                .OrderByDescending(a => a.CreatedTime)
                .ToListAsync();
            list.ForEach(a =>
            {
                ApplySnapshot(a, includeSnapshot: false);
                ApplyDeadline(a);
            });
            return list;
        }

        // 不是自己的報名也回 null，前台一律當作找不到
        public async Task<VendorApplicationDTO?> GetApplicationAsync(Vendor vendor, int id)
        {
            VendorApplicationDTO? dto = await Query(vendor).FirstOrDefaultAsync(a => a.Id == id);
            if (dto != null)
            {
                ApplySnapshot(dto, includeSnapshot: true);
                ApplyDeadline(dto);
            }
            return dto;
        }

        // 待繳費和逾期的附上繳費期限；過了期限、背景工作還沒標記的，也先顯示逾期
        private static void ApplyDeadline(VendorApplicationDTO dto)
        {
            if (dto.PaymentStatus != "unpaid" && dto.PaymentStatus != "expired")
                return;
            dto.PaymentDeadline = PaymentDeadlineService.GetDeadline(dto.ReviewTime, dto.MarketStartDate);
            if (dto.PaymentStatus == "unpaid" && TaiwanTime.Now > dto.PaymentDeadline)
                dto.PaymentStatus = "expired";
        }

        // 品牌、聯絡人、Email 用送出當下的資料；詳情另外附上完整快照
        private static void ApplySnapshot(VendorApplicationDTO dto, bool includeSnapshot)
        {
            ApplicationSnapshotDTO? snapshot = ApplicationSnapshotService.ToDto(
                dto.SnapshotJson, documentTypeId => SubmittedFileUrl(dto.Id, documentTypeId));
            if (snapshot == null)
                return;
            dto.Brand = snapshot.Brand;
            dto.Owner = snapshot.Owner;
            dto.Email = snapshot.Email;
            if (includeSnapshot)
                dto.Snapshot = snapshot;
        }

        private IQueryable<VendorApplicationDTO> Query(Vendor vendor)
        {
            DateTime today = TaiwanTime.Today;
            return from a in _context.VendorApplications
                   where a.VendorId == vendor.VendorId
                   join m in _context.Markets on a.MarketId equals m.MarketId
                   join c in _context.Categories on a.CategoryId equals c.CategoryId into cs
                   from c in cs.DefaultIfEmpty()
                   join p in _context.Payments on a.PaymentId equals p.PaymentId into ps
                   from p in ps.DefaultIfEmpty()
                   select new VendorApplicationDTO
                   {
                       Id = a.VendorApplicationId,
                       ApplicationNo = a.ApplicationNo,
                       // VendorApplication.ReviewStatus：0 待審核 1 已通過 2 未通過 3 逾期未繳費（審核有通過，算 approved）
                       ReviewStatus = a.ReviewStatus == 1 || a.ReviewStatus == 3 ? "approved"
                           : a.ReviewStatus == 2 ? "rejected"
                           : "pending",
                       // 審核通過後才開始繳費；Payment.PaymentStatus：0 未付款 1 已付款 2 已退款
                       // 逾期後才付款成功的仍算逾期（要退款）；已退款就顯示已退款
                       PaymentStatus = a.ReviewStatus == 3 ? (p != null && p.PaymentStatus == 2 ? "refunded" : "expired")
                           : a.ReviewStatus != 1 ? null
                           : p == null || p.PaymentStatus == 0 ? "unpaid"
                           : p.PaymentStatus == 1 ? "paid"
                           : "refunded",
                       ReviewNote = a.ReviewNote,
                       // 主辦方正式公布攤位安排前，攤商看不到攤位編號
                       BoothNumber = m.BoothAssignmentPublishedAt != null ? a.BoothNumber : null,
                       CreatedTime = a.CreatedTime,
                       Brand = vendor.VendorName,
                       Owner = vendor.ContactName,
                       Email = vendor.Email,
                       Category = c == null ? null : c.CategoryName,
                       ProductDescription = a.ProductDescription,
                       NeedElectricity = a.NeedElectricity,
                       ElectricityNote = a.ElectricityNote,
                       SpecialRequest = a.SpecialRequest,
                       SnapshotJson = a.SubmittedSnapshot,
                       ReviewTime = a.ReviewTime,
                       MarketStartDate = m.StartDate,
                       Market = new VendorApplicationMarketDTO
                       {
                           Id = m.MarketId,
                           Name = m.MarketName,
                           City = m.City,
                           Address = m.City + m.District + m.Address,
                           StartDate = m.StartDate ?? DateTime.MinValue,
                           EndDate = m.EndDate ?? DateTime.MinValue,
                           BoothFee = m.BoothFee ?? 0m,
                           PosterUrl = m.PosterUrl,
                           BoothLayoutUrl = m.BoothLayoutUrl,
                           // Markets.Status：2 已下架、4 強制下架算 removed；3 已過期或今天已過結束日當天算 ended
                           State = m.Status == 2 || m.Status == 4 ? "removed"
                               : m.Status == 3 || m.EndDate < today ? "ended"
                               : "open"
                       }
                   };
        }
    }
}
