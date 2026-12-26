using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.ViewModels;
using System.Data;
using System.Data.Common;

namespace prjMarketPie.Controllers
{
    public class AdminMarketController : SuperController
    {
        //讓 ASP.NET Core 幫忙建立MarketpiedbContext，不要Controller自己new
        private readonly MarketpiedbContext _context;
        private readonly NotificationService _notificationService;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly IWebHostEnvironment _env;
        public AdminMarketController(
        MarketpiedbContext context,
        NotificationService notificationService,
        CCurrentPersonService currentPersonService, IWebHostEnvironment env)
        {
            _context = context;
            _notificationService = notificationService;
            _currentPersonService = currentPersonService;
            _env = env;
        }

        //GET: AdminMarket/Index
        [HttpGet]
        [Permission("A0006R")]
        public IActionResult Index(CKeywordViewModel vm)
        {
            //ErrorMessage
            ViewBag.DateError = "";
            //讓搜尋View保持輸入值
            ViewBag.keyword = vm.txtKeyword;
            //讓搜尋View保持輸入值(目前無作用 待改)
            ViewBag.city = vm.selectCity;
            ViewBag.reviewStatus = vm.selectReviewStatus;
            ViewBag.status = vm.selectStatus;
            ViewBag.searchStartDate = vm.searchStartDate;
            ViewBag.searchEndDate = vm.searchEndDate;
            //從資料庫撈資料
            var datas = from m in _context.Markets
                        join o in _context.Organizers on m.OrganizerId equals o.OrganizerId
                        where m.ReviewStatus != 0 // 排除草稿
                        select new
                        {
                            Market = m,
                            OrganizerName = o.OrganizerName
                        };
            //有輸入關鍵字才搜尋
            if (!string.IsNullOrEmpty(vm.txtKeyword))
                datas = datas.Where(t => t.Market.MarketName.Contains(vm.txtKeyword) || t.OrganizerName.Contains(vm.txtKeyword));

            //有選擇城市才搜尋
            if (!string.IsNullOrEmpty(vm.selectCity))
                datas = datas.Where(t => t.Market.City == vm.selectCity);

            //篩選審核進度
            if (vm.selectReviewStatus != null)
                datas = datas.Where(t => t.Market.ReviewStatus == vm.selectReviewStatus);

            //活動進度篩選
            if (vm.selectStatus != null)
                datas = datas.Where(t => t.Market.Status == vm.selectStatus);

            if (vm.searchStartDate != null && vm.searchEndDate != null && vm.searchStartDate > vm.searchEndDate)
            {
                ViewBag.DateError = "開始日期不可晚於結束日期";
            }
            else
            {
                //日期搜尋
                if (vm.searchStartDate != null && vm.searchEndDate != null)
                {
                    DateTime endDate = vm.searchEndDate.Value.Date.AddDays(1);
                    datas = datas.Where(t => t.Market.StartDate < endDate && t.Market.EndDate >= vm.searchStartDate);
                }
                else if (vm.searchStartDate != null)
                    datas = datas.Where(t => t.Market.EndDate >= vm.searchStartDate);
                else if (vm.searchEndDate != null)
                {
                    DateTime endDate = vm.searchEndDate.Value.Date.AddDays(1);
                    datas = datas.Where(t => t.Market.StartDate < endDate);
                }
            }

            //將Market資料包裝到黃框中
            List<CMarketWrap> list = new List<CMarketWrap>();
            foreach (var item in datas)
            {
                CMarketWrap w = new CMarketWrap();
                w.market = item.Market;
                w.OrganizerName = item.OrganizerName;
                list.Add(w);
            }
            return View(list);
        }

        //GET: AdminMarket/Details/1
        [HttpGet]
        [Permission("A0006R")]
        public IActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");
            Market m = _context.Markets.FirstOrDefault(t => t.MarketId == id);

            if (m == null)
                return RedirectToAction("Index");
            Organizer o = _context.Organizers.FirstOrDefault(t => t.OrganizerId == m.OrganizerId);

            CMarketWrap w = new CMarketWrap();
            w.market = m;

            // 取得審核人員姓名
            if (m.ReviewedBy.HasValue)
            {
                w.ReviewerName = _context.Staffs
                    .AsNoTracking()
                    .Where(s => s.StaffId == m.ReviewedBy.Value)
                    .Select(s => s.StaffName)
                    .FirstOrDefault();
            }

            // 查詢這場市集的招募類別
            w.CategoryNames = (
                from mc in _context.MarketCategories
                join c in _context.Categories
                    on mc.CategoryId equals c.CategoryId
                where mc.MarketId == m.MarketId
                orderby c.CategoryId
                select c.CategoryName
            ).ToList();

            // 查詢這場市集的每日活動時間
            w.Schedules = _context.MarketSchedules
                .AsNoTracking()
                .Where(s => s.MarketId == m.MarketId)
                .OrderBy(s => s.ScheduleDate)
                .ToList();



            // 查詢攤位配置與攤商品牌名稱
            w.BoothDetails = (
                from b in _context.MarketBooths.AsNoTracking()

                join a in _context.VendorApplications.AsNoTracking()
                    on b.VendorApplicationId equals (int?)a.VendorApplicationId
                    into applicationGroup
                from a in applicationGroup.DefaultIfEmpty()

                join v in _context.Vendors.AsNoTracking()
                    on a.VendorId equals v.VendorId
                    into vendorGroup
                from v in vendorGroup.DefaultIfEmpty()

                where b.MarketId == m.MarketId
                orderby b.BoothNumber

                select new CMarketBoothDetail
                {
                    BoothNumber = b.BoothNumber,
                    VendorApplicationId = b.VendorApplicationId,
                    VendorName = v != null ? v.VendorName : null
                }
            ).ToList();

            if (o != null)
                w.OrganizerName = o.OrganizerName;
            else
                w.OrganizerName = "查無主辦單位";

            //撈這個市集底下購買的廣告方案
            ViewBag.Promotions = from mp in _context.MarketPromotions
                                 join p in _context.PromotionPlans on mp.PromotionPlanId equals p.PromotionPlanId
                                 where mp.MarketId == id
                                 orderby mp.StartDate descending
                                 select new
                                 {
                                     PlanName = p.PlanName,
                                     mp.StartDate,
                                     mp.EndDate,
                                     mp.DailyPrice,
                                     mp.TotalAmount
                                 };

            return View(w);
        }

        //GET: AdminMarket/Edit/1
        [HttpGet]
        [Permission("A0006U")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");
            Market m = _context.Markets.FirstOrDefault(t => t.MarketId == id);
            if (m == null)
                return RedirectToAction("Index");
            Organizer o = _context.Organizers.FirstOrDefault(t => t.OrganizerId == m.OrganizerId);

            CMarketWrap w = new CMarketWrap();
            w.market = m;
            // 查詢市集的每日活動時間
            w.Schedules = _context.MarketSchedules
                .AsNoTracking()
                .Where(s => s.MarketId == m.MarketId)
                .OrderBy(s => s.ScheduleDate)
                .ToList();

            // 查詢市集的招募類別
            w.CategoryNames = (
                from mc in _context.MarketCategories
                join c in _context.Categories
                    on mc.CategoryId equals c.CategoryId
                where mc.MarketId == m.MarketId
                orderby c.CategoryId
                select c.CategoryName
            ).ToList();
            if (o != null)
                w.OrganizerName = o.OrganizerName;
            else
                w.OrganizerName = "查無主辦單位";
            return View(w);
        }

        //POST: AdminMarket/Edit
        [HttpPost]
        [Permission("A0006U")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CMarketWrap w)
        {
            if (id != w.MarketId)
                return BadRequest(); //400
            Market m = _context.Markets.FirstOrDefault(t => t.MarketId == id);
            if (m == null)
                return RedirectToAction("Index");

            // 城市白名單驗證
            string[] allowedCities =
            {
                "臺北市", "新北市", "桃園市",
                "臺中市", "臺南市", "高雄市",
                "基隆市", "新竹市", "嘉義市",
                "新竹縣", "苗栗縣", "彰化縣",
                "南投縣", "雲林縣", "嘉義縣",
                "屏東縣", "宜蘭縣", "花蓮縣",
                "臺東縣"
            };
            if (!allowedCities.Contains(w.City))
            {
                ModelState.AddModelError(
                    nameof(w.City),
                    "請選擇有效的城市"
                );
            }

            // 活動日期驗證
            if (w.StartDate > w.EndDate)
            {
                ModelState.AddModelError(
                    nameof(w.StartDate),
                    "活動開始時間不可晚於活動結束時間"
                );
            }
            // 報名日期驗證
            if (w.ApplicationStartDate > w.ApplicationEndDate)
            {
                ModelState.AddModelError(
                    nameof(w.ApplicationStartDate),
                    "報名開始時間不可晚於報名結束時間"
                );
            }
            // 報名截止時間不可晚於活動開始時間
            if (w.ApplicationEndDate > w.StartDate)
            {
                ModelState.AddModelError(
                    nameof(w.ApplicationEndDate),
                    "報名截止時間不可晚於活動開始時間"
                );
            }

            // 市集海報驗證
            if (w.PosterFile != null)
            {
                const long maxFileSize = 5 * 1024 * 1024;

                if (w.PosterFile.Length == 0 ||
                    w.PosterFile.Length > maxFileSize)
                {
                    ModelState.AddModelError(
                        nameof(w.PosterFile),
                        "圖片大小必須介於 1 Byte 至 5 MB");
                }
                else
                {
                    var extension = Path.GetExtension(
                        w.PosterFile.FileName).ToLowerInvariant();

                    string[] allowedExtensions =
                    {
            ".jpg", ".jpeg", ".png", ".webp"
        };

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError(
                            nameof(w.PosterFile),
                            "只允許上傳 JPG、PNG、WebP 圖片");
                    }
                    else
                    {
                        // 檢查圖片的檔案簽章，不只相信副檔名
                        byte[] header = new byte[12];

                        using var stream = w.PosterFile.OpenReadStream();
                        int bytesRead = stream.Read(header, 0, header.Length);

                        bool isJpeg =
                            bytesRead >= 3 &&
                            header[0] == 0xFF &&
                            header[1] == 0xD8 &&
                            header[2] == 0xFF;

                        bool isPng =
                            bytesRead >= 8 &&
                            header.AsSpan(0, 8).SequenceEqual(
                                new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });

                        bool isWebp =
                            bytesRead >= 12 &&
                            header.AsSpan(0, 4).SequenceEqual(
                                "RIFF"u8) &&
                            header.AsSpan(8, 4).SequenceEqual(
                                "WEBP"u8);

                        bool validFormat = extension switch
                        {
                            ".jpg" or ".jpeg" => isJpeg,
                            ".png" => isPng,
                            ".webp" => isWebp,
                            _ => false
                        };

                        if (!validFormat)
                        {
                            ModelState.AddModelError(
                                nameof(w.PosterFile),
                                "圖片內容與副檔名不符");
                        }
                    }
                }
            }

            // 攤位配置圖驗證
            if (w.BoothLayoutFile != null)
            {
                const long maxFileSize = 5 * 1024 * 1024;

                if (w.BoothLayoutFile.Length == 0 ||
                    w.BoothLayoutFile.Length > maxFileSize)
                {
                    ModelState.AddModelError(
                        nameof(w.BoothLayoutFile),
                        "圖片大小必須介於 1 Byte 至 5 MB");
                }
                else
                {
                    string extension = Path.GetExtension(
                        w.BoothLayoutFile.FileName).ToLowerInvariant();

                    string[] allowedExtensions =
                    {
            ".jpg", ".jpeg", ".png", ".webp"
        };

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError(
                            nameof(w.BoothLayoutFile),
                            "只允許上傳 JPG、PNG、WebP 圖片");
                    }
                    else
                    {
                        byte[] header = new byte[12];

                        using var stream = w.BoothLayoutFile.OpenReadStream();
                        int bytesRead = stream.Read(header, 0, header.Length);

                        bool isJpeg =
                            bytesRead >= 3 &&
                            header[0] == 0xFF &&
                            header[1] == 0xD8 &&
                            header[2] == 0xFF;

                        bool isPng =
                            bytesRead >= 8 &&
                            header.AsSpan(0, 8).SequenceEqual(
                                new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });

                        bool isWebp =
                            bytesRead >= 12 &&
                            header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                            header.AsSpan(8, 4).SequenceEqual("WEBP"u8);

                        bool validFormat = extension switch
                        {
                            ".jpg" or ".jpeg" => isJpeg,
                            ".png" => isPng,
                            ".webp" => isWebp,
                            _ => false
                        };

                        if (!validFormat)
                        {
                            ModelState.AddModelError(
                                nameof(w.BoothLayoutFile),
                                "圖片內容與副檔名不符");
                        }
                    }
                }
            }


            if (!ModelState.IsValid)
            {
                Organizer o = _context.Organizers.FirstOrDefault(
                    t => t.OrganizerId == m.OrganizerId);

                w.OrganizerName = o?.OrganizerName ?? "查無主辦單位";
                w.MarketNo = m.MarketNo;

                w.PosterUrl = m.PosterUrl;
                w.BoothLayoutUrl = m.BoothLayoutUrl;

                // 驗證失敗時重新載入每日活動時間
                w.Schedules = _context.MarketSchedules
                    .AsNoTracking()
                    .Where(s => s.MarketId == m.MarketId)
                    .OrderBy(s => s.ScheduleDate)
                    .ToList();

                // 驗證失敗時重新載入招募類別
                w.CategoryNames = (
                    from mc in _context.MarketCategories
                    join c in _context.Categories
                        on mc.CategoryId equals c.CategoryId
                    where mc.MarketId == m.MarketId
                    orderby c.CategoryId
                    select c.CategoryName
                ).ToList();

                return View(w);
            }
            //驗證通過才更新資料庫
            //m.MarketNo = w.MarketNo;
            m.MarketName = w.MarketName;
            m.Description = w.Description;
            m.ContactEmail = w.ContactEmail;
            m.StartDate = w.StartDate;
            m.EndDate = w.EndDate;
            m.ApplicationStartDate = w.ApplicationStartDate;
            m.ApplicationEndDate = w.ApplicationEndDate;
            m.City = w.City;
            m.District = w.District;
            m.Address = w.Address;
            m.BoothFee = (int)w.BoothFee;
            m.BoothLimit = w.BoothLimit;
            m.BoothWidth = w.BoothWidth;
            m.BoothDepth = w.BoothDepth;
            m.RecruitmentRequirements = w.RecruitmentRequirements;
            m.UpdatedTime = TaiwanTime.Now;

            List<string> uploadedFilePaths = new();

            try
            {
                if (w.PosterFile != null)
                {
                    string webRoot = _env.WebRootPath
                        ?? Path.Combine(_env.ContentRootPath, "wwwroot");

                    string uploadFolder = Path.Combine(
                        webRoot, "uploads", "markets", "posters");

                    Directory.CreateDirectory(uploadFolder);

                    string extension = Path.GetExtension(
                        w.PosterFile.FileName).ToLowerInvariant();

                    string fileName = $"{Guid.NewGuid():N}{extension}";

                    string uploadedFilePath = Path.Combine(
                        uploadFolder, fileName);

                    uploadedFilePaths.Add(uploadedFilePath);

                    using (var stream = new FileStream(
                        uploadedFilePath,
                        FileMode.CreateNew))
                    {
                        w.PosterFile.CopyTo(stream);
                    }

                    // 資料庫只儲存網站相對路徑
                    m.PosterUrl = $"/uploads/markets/posters/{fileName}";
                }

                if (w.BoothLayoutFile != null)
                {
                    string webRoot = _env.WebRootPath
                        ?? Path.Combine(_env.ContentRootPath, "wwwroot");

                    string uploadFolder = Path.Combine(
                        webRoot, "uploads", "markets", "booth-layouts");

                    Directory.CreateDirectory(uploadFolder);

                    string extension = Path.GetExtension(
                        w.BoothLayoutFile.FileName).ToLowerInvariant();

                    string fileName = $"{Guid.NewGuid():N}{extension}";

                    string filePath = Path.Combine(uploadFolder, fileName);

                    // 先記錄路徑，確保寫入中途失敗也能清理
                    uploadedFilePaths.Add(filePath);

                    using (var stream = new FileStream(
                        filePath, FileMode.CreateNew))
                    {
                        w.BoothLayoutFile.CopyTo(stream);
                    }

                    m.BoothLayoutUrl =
                        $"/uploads/markets/booth-layouts/{fileName}";
                }

                _context.SaveChanges();

            }
            catch (Exception)
            {
                // 如果圖片已寫入，但資料庫儲存失敗，清理新圖片
                foreach (string path in uploadedFilePaths)
                {
                    try
                    {
                        if (System.IO.File.Exists(path))
                            System.IO.File.Delete(path);
                    }
                    catch (IOException)
                    {
                        // 避免清理失敗掩蓋原本的儲存錯誤
                    }
                }

                ModelState.AddModelError(
                    "",
                    "儲存失敗，請稍後再試");

                Organizer? organizer = _context.Organizers
                    .FirstOrDefault(o => o.OrganizerId == m.OrganizerId);

                w.OrganizerName =
                    organizer?.OrganizerName ?? "查無主辦單位";

                w.MarketNo = m.MarketNo;
                w.PosterUrl = m.PosterUrl;
                w.BoothLayoutUrl = m.BoothLayoutUrl;

                w.Schedules = _context.MarketSchedules
                    .AsNoTracking()
                    .Where(s => s.MarketId == m.MarketId)
                    .OrderBy(s => s.ScheduleDate)
                    .ToList();

                w.CategoryNames = (
                    from mc in _context.MarketCategories
                    join c in _context.Categories
                        on mc.CategoryId equals c.CategoryId
                    where mc.MarketId == m.MarketId
                    orderby c.CategoryId
                    select c.CategoryName
                ).ToList();

                return View(w);
            }

            return RedirectToAction("Details", new { id = m.MarketId });
        }

        //GET: AdminMarket/Review/1
        [HttpGet]
        [Permission("A0005U")]
        public IActionResult Review(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Market m = _context.Markets.FirstOrDefault(t => t.MarketId == id);
            if (m == null)
                return RedirectToAction("Index");
            Organizer o = _context.Organizers.FirstOrDefault(t => t.OrganizerId == m.OrganizerId);

            CMarketReviewViewModel vm = new CMarketReviewViewModel
            {
                MarketId = m.MarketId,
                MarketName = m.MarketName,
                OrganizerName = o?.OrganizerName ?? "查無主辦單位",
                ReviewStatusText = GetReviewStatusText(m.ReviewStatus),
                ReviewNote = m.ReviewNote
            };
            return View(vm);
        }

        // POST: AdminMarket/Review
        [HttpPost]
        [Permission("A0005U")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(CMarketReviewViewModel vm)
        {
            // 取得目前登入的平台人員 ID
            int? staffId = _currentPersonService.GetLoginStaffId();

            if (!staffId.HasValue)
            {
                TempData["Message"] = "無法取得目前登入的平台人員資料，請重新登入";
                return RedirectToAction("Login", "Account");
            }

            // 確保審核狀態與刊登額度歸還一起成功或失敗
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            Market? m = await _context.Markets
                .FirstOrDefaultAsync(t => t.MarketId == vm.MarketId);

            if (m == null)
            {
                await transaction.RollbackAsync();
                return RedirectToAction("Index");
            }

            // 只有待審核狀態可以進行平台審核
            if (m.ReviewStatus != 1)
            {
                ModelState.AddModelError(
                    "",
                    "只有待審核的市集可以進行審核");
            }

            // 審核狀態白名單
            if (vm.ReviewStatus != 2 &&
                vm.ReviewStatus != 3 &&
                vm.ReviewStatus != 4)
            {
                ModelState.AddModelError(
                    nameof(vm.ReviewStatus),
                    "請選擇有效的審核結果");
            }

            // 退回修改、審核不通過必須填寫原因
            if ((vm.ReviewStatus == 2 || vm.ReviewStatus == 4) &&
                string.IsNullOrWhiteSpace(vm.ReviewNote))
            {
                ModelState.AddModelError(
                    nameof(vm.ReviewNote),
                    "退回修改或審核不通過時，必須填寫審核訊息");
            }


            // 審核通過前，確認活動尚未結束
            if (vm.ReviewStatus == 3)
            {
                // 以台灣日期為準，不受伺服器時區影響
                TimeZoneInfo taiwanTimeZone =
                    TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");

                DateTime taiwanToday = TimeZoneInfo
                    .ConvertTimeFromUtc(DateTime.UtcNow, taiwanTimeZone)
                    .Date;

                if (!m.EndDate.HasValue)
                {
                    ModelState.AddModelError(
                        nameof(vm.ReviewStatus),
                        "此市集未設定活動結束日期，無法審核通過");
                }
                else if (m.EndDate.Value.Date < taiwanToday)
                {
                    ModelState.AddModelError(
                        nameof(vm.ReviewStatus),
                        "此市集活動已結束，無法審核通過");
                }
            }


            // 查詢這場市集尚未歸還的刊登額度使用紀錄
            var activeUsages = await _context.ListingCreditUsages
                .Where(u =>
                    u.MarketId == m.MarketId &&
                    u.ReturnedTime == null)
                .ToListAsync();

            if (activeUsages.Count != 1)
            {
                ModelState.AddModelError(
                    "",
                    "此市集的刊登額度使用紀錄異常，請確認送審扣額度是否成功");
            }
            else
            {
                // 確認使用紀錄屬於該主辦方已付款的購買方案
                bool validPurchase =
                    await _context.ListingPlanPurchases.AnyAsync(p =>
                        p.PurchaseId == activeUsages[0].PurchaseId &&
                        p.OrganizerId == m.OrganizerId &&
                        p.PaymentId != null);

                if (!validPurchase)
                {
                    ModelState.AddModelError(
                        "",
                        "刊登額度使用紀錄與主辦方的已付款方案不符");
                }
            }

            // 驗證失敗，回到審核頁面
            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();

                Organizer? organizer = await _context.Organizers
                    .FirstOrDefaultAsync(o => o.OrganizerId == m.OrganizerId);

                vm.MarketName = m.MarketName;
                vm.OrganizerName =
                    organizer?.OrganizerName ?? "查無主辦單位";
                vm.ReviewStatusText =
                    GetReviewStatusText(m.ReviewStatus);

                return View(vm);
            }

            DateTime now = TaiwanTime.Now;

            // 更新審核狀態
            m.ReviewStatus = vm.ReviewStatus.Value;
            m.ReviewNote = vm.ReviewNote;
            m.ReviewedTime = now;
            m.ReviewedBy = staffId.Value;
            m.UpdatedTime = now;

            if (vm.ReviewStatus == 2)
            {
                // 退回修改：每次重新給予 7 天
                // 額度繼續保留，不歸還
                m.CorrectionDeadline = now.AddDays(7);
            }
            else if (vm.ReviewStatus == 3)
            {
                // 審核通過：不再扣額度，直接首次上架
                m.Status = 1;
                m.CorrectionDeadline = null;
            }
            else if (vm.ReviewStatus == 4)
            {
                // 審核不通過：歸還原本扣除的額度
                activeUsages[0].ReturnedTime = now;
                activeUsages[0].ReturnReason = "審核不通過";

                m.CorrectionDeadline = null;
            }

            // 審核完成：發送小鈴鐺通知給主辦方
            Organizer? targetOrganizer = await _context.Organizers
                    .FirstOrDefaultAsync(o => o.OrganizerId == m.OrganizerId);

            if (targetOrganizer != null)
            {
                string noteSuffix = !string.IsNullOrWhiteSpace(vm.ReviewNote)
                    ? $" 審核備註：{vm.ReviewNote}"
                    : "";
                string title = "";
                string content = "";

                if (vm.ReviewStatus == 3) // 審核通過
                {
                    title = $"市集審核通過：「{m.MarketName}」已上架";
                    content = $"恭喜！你的市集「{m.MarketName}」已通過平台審核並正式公開上架。{noteSuffix}";
                }
                else if (vm.ReviewStatus == 2) // 退回修改
                {
                    title = $"市集需補件修改：「{m.MarketName}」";
                    content = $"你的市集「{m.MarketName}」已被平台人員退回修改。{noteSuffix} 請於 7天內完成修改並重新送審。";
                }
                else if (vm.ReviewStatus == 4) // 審核不通過
                {
                    title = $"市集審核未通過：「{m.MarketName}」";
                    content = $"很抱歉，你的市集「{m.MarketName}」未通過平台審核。{noteSuffix}系統已自動退還本次扣除之刊登額度。";
                }

                if (!string.IsNullOrEmpty(title))
                {
                    _notificationService.Add(
                        new List<int> { targetOrganizer.AccountId },
                        NotificationService.TypeMarketReviewed,
                        null,
                        m.MarketId,
                        title,
                        content);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction(
                "Details",
                new { id = m.MarketId });
        }



        ////POST: AdminMarket/Review
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Review(CMarketReviewViewModel vm)
        //{
        //    Market m = _context.Markets.FirstOrDefault(
        //        t => t.MarketId == vm.MarketId);

        //    if (m == null)
        //        return RedirectToAction("Index");

        //    // 審核狀態白名單 結果只能是 2、3、4
        //    if (vm.ReviewStatus != 2 &&
        //        vm.ReviewStatus != 3 &&
        //        vm.ReviewStatus != 4)
        //    {
        //        ModelState.AddModelError(
        //            nameof(vm.ReviewStatus),
        //            "請選擇有效的審核結果"
        //        );
        //    }

        //    // 退回修改或審核不通過時，審核訊息必填
        //    if ((vm.ReviewStatus == 2 || vm.ReviewStatus == 4)
        //        && string.IsNullOrWhiteSpace(vm.ReviewNote))
        //    {
        //        ModelState.AddModelError(
        //            nameof(vm.ReviewNote),
        //            "退回修改或審核不通過時，必須填寫審核訊息"
        //        );
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        Organizer o = _context.Organizers.FirstOrDefault(
        //            t => t.OrganizerId == m.OrganizerId);

        //        // 這些資料不相信 POST，重新從資料庫補
        //        vm.MarketName = m.MarketName;
        //        vm.OrganizerName =
        //            o?.OrganizerName ?? "查無主辦單位";

        //        vm.ReviewStatusText =
        //            GetReviewStatusText(m.ReviewStatus);

        //        return View(vm);
        //    }

        //    // 驗證通過才更新資料庫
        //    m.ReviewStatus = vm.ReviewStatus.Value;
        //    m.ReviewNote = vm.ReviewNote;
        //    m.ReviewedTime = TaiwanTime.Now;

        //    _context.SaveChanges();

        //    return RedirectToAction("Details", new { id = m.MarketId });
        //}


        //TODO:暫時使用，待更新
        //0草稿 1待審核 2退回修改 3審核通過 4審核不通過
        private string GetReviewStatusText(int status)
        {
            if (status == 0)
                return "草稿";
            if (status == 1)
                return "待審核";
            if (status == 2)
                return "退回修改";
            if (status == 3)
                return "審核通過";
            if (status == 4)
                return "審核不通過";

            return "未知";
        }
    }
}