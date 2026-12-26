using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using System.Data;
using static prjMarketPie.DTO.OrganizerMarketBoothsUpdateDTO;

namespace prjMarketPie.Services
{
    public class OrganizerMarketService
    {
        private readonly MarketpiedbContext _context;

        public OrganizerMarketService(MarketpiedbContext context)
        {
            _context = context;
        }


        // 自動將已結束的市集更新為「已過期」
        public async Task<int> ExpireMarketsAsync()
        {
            // 取得台灣目前日期，不依賴伺服器所在時區
            TimeZoneInfo taiwanTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");

            DateTime taiwanToday = TimeZoneInfo
                .ConvertTimeFromUtc(DateTime.UtcNow, taiwanTimeZone)
                .Date;

            // 只更新已上架或自行下架，而且活動已結束的市集
            int count = await _context.Markets
                .Where(m =>
                    m.EndDate.HasValue &&
                    m.EndDate.Value < taiwanToday &&
                    (m.Status == 1 || m.Status == 2))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Status, 3));

            return count;
        }


        // 建立市集草稿
        public async Task<Market> CreateDraftAsync(
    int organizerId,
    OrganizerMarketDraftCreateDTO dto)
        {
            // 1. 取得關聯資料
            List<int> categoryIds = dto.CategoryIds ?? new();
            List<OrganizerMarketScheduleDTO> schedules = dto.Schedules ?? new();
            List<string> boothNumbers = dto.BoothNumbers ?? new();

            // 2. 驗證關聯資料
            List<string> errors = new();

            if (categoryIds.Any(id => id <= 0) ||
                categoryIds.Count != categoryIds.Distinct().Count())
            {
                errors.Add("招募類別不可包含無效或重複的類別");
            }

            if (schedules.Any(s => s == null ||
                                   s.StartTime >= s.EndTime))
            {
                errors.Add("每日活動結束時間必須晚於開始時間");
            }

            if (schedules
                .GroupBy(s => s.ScheduleDate)
                .Any(g => g.Count() > 1))
            {
                errors.Add("同一日期不可重複設定活動時間");
            }

            // 攤位編號不可空白或重複（忽略前後空白與大小寫）
            if (boothNumbers.Any(n => string.IsNullOrWhiteSpace(n)) ||
                boothNumbers.Select(n => n?.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() != boothNumbers.Count)
            {
                errors.Add("攤位編號不可空白或重複");
            }

            // 有建立攤位編號時，必須先設定攤位名額
            if (boothNumbers.Count > 0 && !dto.BoothLimit.HasValue)
            {
                errors.Add("請先設定攤位名額，再建立攤位編號");
            }

            // 已建立攤位數量不可超過攤位名額
            if (dto.BoothLimit.HasValue &&
                boothNumbers.Count > dto.BoothLimit.Value)
            {
                errors.Add("已建立的攤位編號數量不可超過攤位名額");
            }

            if (errors.Count > 0)
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException(string.Join("；", errors));
            }

            // 3. 開始資料庫交易
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // 4. 產生市集編號
            string marketNo = await GenerateMarketNoAsync();

            // 5. 建立市集主表
            Market market = new Market
            {
                MarketNo = marketNo,
                OrganizerId = organizerId,

                MarketName = dto.MarketName.Trim(),
                Description = dto.Description,
                PosterUrl = dto.PosterUrl,
                ContactEmail = dto.ContactEmail,

                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ApplicationStartDate = dto.ApplicationStartDate,
                ApplicationEndDate = dto.ApplicationEndDate,

                City = dto.City,
                District = dto.District,
                Address = dto.Address,

                BoothFee = dto.BoothFee,
                BoothLimit = dto.BoothLimit,
                RecruitmentRequirements = dto.RecruitmentRequirements,

                BoothLayoutUrl = dto.BoothLayoutUrl,
                BoothWidth = dto.BoothWidth,
                BoothDepth = dto.BoothDepth,

                Status = 0,
                ReviewStatus = 0,
                CreatedTime = TaiwanTime.Now
            };

            _context.Markets.Add(market);
            await _context.SaveChangesAsync();

            // 此時資料庫已產生 MarketId
            int marketId = market.MarketId;

            // 6. 新增市集招募類別
            foreach (int categoryId in categoryIds)
            {
                _context.MarketCategories.Add(new MarketCategory
                {
                    MarketId = marketId,
                    CategoryId = categoryId
                });
            }

            // 7. 新增每日活動時間
            foreach (var schedule in schedules)
            {
                _context.MarketSchedules.Add(new MarketSchedule
                {
                    MarketId = marketId,
                    ScheduleDate = schedule.ScheduleDate,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime
                });
            }

            // 8. 新增攤位編號
            foreach (string boothNumber in boothNumbers)
            {
                _context.MarketBooths.Add(new MarketBooth
                {
                    MarketId = marketId,
                    BoothNumber = boothNumber.Trim(),
                    VendorApplicationId = null
                });
            }

            // 9. 儲存關聯資料
            await _context.SaveChangesAsync();

            // 10. 全部成功才提交交易
            await transaction.CommitAsync();

            return market;
        }

        // 更新市集草稿
        public async Task<Market?> UpdateDraftAsync(
            int organizerId,
            int marketId,
            OrganizerMarketDraftUpdateDTO dto)
        {
            // 1. 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.ReadCommitted);

            // 2. 取得這場市集專用的交易鎖
            var lockResults = await _context.Database
                .SqlQueryRaw<int>(
                    """
        DECLARE @result INT;

        EXEC @result = sp_getapplock
            @Resource = {0},
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 10000;

        SELECT @result AS Value;
        """,
                    $"MarketBoothConfig_{marketId}")
                .ToListAsync();

            int lockResult = lockResults.Single();

            if (lockResult < 0)
            {
                throw new InvalidOperationException(
                    "目前有其他操作正在修改攤位配置，請稍後再試");
            }

            // 1. 查詢目前主辦方的市集
            Market? market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return null;

            // 已開始安排攤位後，禁止透過草稿編輯 API 修改市集資料
            if (market.BoothAssignmentStartedAt != null)
            {
                throw new InvalidOperationException(
                    "已開始安排攤位，無法透過草稿編輯功能修改攤位配置");
            }

            // 2. 草稿或退回修改狀態可以編輯
            if (market.ReviewStatus != 0 && market.ReviewStatus != 2)
            {
                throw new InvalidOperationException(
                    "只有草稿或退回修改狀態的市集可以編輯");
            }

            // 3. 取得關聯資料
            List<int> categoryIds = dto.CategoryIds ?? new();
            List<OrganizerMarketScheduleDTO> schedules = dto.Schedules ?? new();
            List<string> boothNumbers = dto.BoothNumbers ?? new();

            // 4. 驗證關聯資料
            List<string> errors = new();

            if (string.IsNullOrWhiteSpace(dto.MarketName))
            {
                errors.Add("請輸入市集名稱");
            }

            if (categoryIds.Any(id => id <= 0) ||
                categoryIds.Count != categoryIds.Distinct().Count())
            {
                errors.Add("招募類別不可包含無效或重複的類別");
            }

            if (schedules.Any(s =>
                s == null || s.StartTime >= s.EndTime))
            {
                errors.Add("每日活動結束時間必須晚於開始時間");
            }

            if (schedules
                .Where(s => s != null)
                .GroupBy(s => s.ScheduleDate)
                .Any(g => g.Count() > 1))
            {
                errors.Add("同一日期不可重複設定活動時間");
            }

            if (boothNumbers.Any(n => string.IsNullOrWhiteSpace(n)) ||
                boothNumbers.Select(n => n?.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() != boothNumbers.Count)
            {
                errors.Add("攤位編號不可空白或重複");
            }

            // 有填寫攤位名額時，必須大於 0
            if (dto.BoothLimit.HasValue && dto.BoothLimit.Value <= 0)
            {
                errors.Add("攤位名額必須大於 0");
            }

            // 已建立攤位編號時，必須設定有效名額
            if (boothNumbers.Count > 0 &&
                (!dto.BoothLimit.HasValue || dto.BoothLimit.Value <= 0))
            {
                errors.Add("請先設定有效的攤位名額，再建立攤位編號");
            }

            // 已建立攤位數量不可超過攤位名額
            if (dto.BoothLimit.HasValue &&
                boothNumbers.Count > dto.BoothLimit.Value)
            {
                errors.Add("已建立的攤位編號數量不可超過攤位名額");
            }

            if (errors.Count > 0)
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException(string.Join("；", errors));
            }

            // 6. 更新 Markets 主表
            market.MarketName = dto.MarketName!.Trim();
            market.Description = dto.Description;
            market.PosterUrl = dto.PosterUrl;
            market.ContactEmail = dto.ContactEmail;

            market.StartDate = dto.StartDate;
            market.EndDate = dto.EndDate;

            market.ApplicationStartDate = dto.ApplicationStartDate;
            market.ApplicationEndDate = dto.ApplicationEndDate;

            market.City = dto.City;
            market.District = dto.District;
            market.Address = dto.Address;

            market.BoothFee = dto.BoothFee;
            market.BoothLimit = dto.BoothLimit;
            market.RecruitmentRequirements = dto.RecruitmentRequirements;

            market.BoothLayoutUrl = dto.BoothLayoutUrl;
            market.BoothWidth = dto.BoothWidth;
            market.BoothDepth = dto.BoothDepth;

            market.UpdatedTime = TaiwanTime.Now;

            // 7. 刪除原本的招募類別
            await _context.MarketCategories
                .Where(mc => mc.MarketId == marketId)
                .ExecuteDeleteAsync();

            // 8. 刪除原本的每日活動時間
            await _context.MarketSchedules
                .Where(ms => ms.MarketId == marketId)
                .ExecuteDeleteAsync();

            // 9. 新增目前的招募類別
            foreach (int categoryId in categoryIds)
            {
                _context.MarketCategories.Add(new MarketCategory
                {
                    MarketId = marketId,
                    CategoryId = categoryId
                });
            }

            // 10. 新增目前的每日活動時間
            foreach (var schedule in schedules)
            {
                _context.MarketSchedules.Add(new MarketSchedule
                {
                    MarketId = marketId,
                    ScheduleDate = schedule.ScheduleDate,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime
                });
            }

            // 11. 差異更新攤位編號

            // 取得資料庫原本的攤位
            List<MarketBooth> existingBooths = await _context.MarketBooths
                .Where(mb => mb.MarketId == marketId)
                .ToListAsync();

            // 整理前端傳來的攤位編號
            List<string> normalizedNumbers = boothNumbers
                .Select(n => n.Trim())
                .ToList();

            // 找出已經不需要的攤位
            List<MarketBooth> boothsToDelete = existingBooths
                .Where(mb => !normalizedNumbers.Contains(
                    mb.BoothNumber,
                    StringComparer.OrdinalIgnoreCase))
                .ToList();

            // 已分配攤商的攤位禁止刪除
            if (boothsToDelete.Any(mb => mb.VendorApplicationId != null))
            {
                throw new System.ComponentModel.DataAnnotations.ValidationException(
                    "已分配給攤商的攤位不可刪除");
            }

            // 刪除不再使用的攤位
            _context.MarketBooths.RemoveRange(boothsToDelete);

            // 新增尚不存在的攤位
            foreach (string boothNumber in normalizedNumbers)
            {
                bool exists = existingBooths.Any(mb =>
                    string.Equals(
                        mb.BoothNumber,
                        boothNumber,
                        StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    _context.MarketBooths.Add(new MarketBooth
                    {
                        MarketId = marketId,
                        BoothNumber = boothNumber,
                        VendorApplicationId = null
                    });
                }
            }

            // 13. 儲存全部修改
            await _context.SaveChangesAsync();

            // 14. 提交交易
            await transaction.CommitAsync();

            return market;
        }

        // 刪除市集草稿
        public async Task<bool> DeleteDraftAsync(
            int organizerId,
            int marketId)
        {
            // 1. 確認市集存在且屬於目前主辦方
            Market? market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return false;

            // 2. 只允許刪除草稿
            if (market.ReviewStatus != 0)
                throw new InvalidOperationException(
                    "只有草稿狀態的市集可以刪除");

            // 3. 檢查是否存在需要保留的業務紀錄
            bool hasBusinessRecords =
                await _context.ListingCreditUsages.AnyAsync(x => x.MarketId == marketId) ||
                await _context.MarketAnnouncements.AnyAsync(x => x.MarketId == marketId) ||
                await _context.MarketChangeRequests.AnyAsync(x => x.MarketId == marketId) ||
                await _context.MarketPromotions.AnyAsync(x => x.MarketId == marketId) ||
                await _context.Notifications.AnyAsync(x => x.MarketId == marketId) ||
                await _context.OrganizerRecords.AnyAsync(x => x.MarketId == marketId) ||
                await _context.SupportTickets.AnyAsync(x => x.MarketId == marketId) ||
                await _context.VendorApplications.AnyAsync(x => x.MarketId == marketId) ||
                await _context.VendorMarketFavorites.AnyAsync(x => x.MarketId == marketId) ||
                await _context.VendorRecords.AnyAsync(x => x.MarketId == marketId);

            if (hasBusinessRecords)
                throw new InvalidOperationException(
                    "此草稿已有相關業務紀錄，無法直接刪除");

            // 4. 開始資料庫交易
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // 5. 刪除草稿附屬資料
            await _context.MarketCategories
                .Where(x => x.MarketId == marketId)
                .ExecuteDeleteAsync();

            await _context.MarketSchedules
                .Where(x => x.MarketId == marketId)
                .ExecuteDeleteAsync();

            await _context.MarketBooths
                .Where(x => x.MarketId == marketId)
                .ExecuteDeleteAsync();

            await _context.MarketImages
                .Where(x => x.MarketId == marketId)
                .ExecuteDeleteAsync();

            // 6. 刪除市集主表
            _context.Markets.Remove(market);

            await _context.SaveChangesAsync();

            // 7. 全部成功才提交
            await transaction.CommitAsync();

            return true;
        }


        // 取得主辦方的市集列表
        public async Task<List<OrganizerMarketListDTO>> GetMarketsAsync(
    int organizerId)
        {
            return await _context.Markets
                .AsNoTracking()
                .Where(m => m.OrganizerId == organizerId)
                .OrderByDescending(m => m.CreatedTime)
                .ThenByDescending(m => m.MarketId)
                .Select(m => new OrganizerMarketListDTO
                {
                    MarketId = m.MarketId,
                    MarketNo = m.MarketNo,
                    MarketName = m.MarketName,

                    StartDate = m.StartDate,
                    EndDate = m.EndDate,

                    ApplicationStartDate = m.ApplicationStartDate,
                    ApplicationEndDate = m.ApplicationEndDate,

                    City = m.City,
                    District = m.District,
                    PosterUrl = m.PosterUrl,

                    Status = m.Status,
                    ReviewStatus = m.ReviewStatus,

                    CreatedTime = m.CreatedTime,

                    BoothFee = m.BoothFee,
                    BoothLimit = m.BoothLimit,
                    ReviewNote = m.ReviewNote
                })
                .ToListAsync();
        }


        // 取得主辦方的市集詳細資訊
        public async Task<OrganizerMarketDetailDTO?> GetMarketByIdAsync(
            int organizerId,
            int marketId)
        {
            // 1. 取得市集基本資料
            OrganizerMarketDetailDTO? market = await _context.Markets
                .AsNoTracking()
                .Where(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId)
                .Select(m => new OrganizerMarketDetailDTO
                {
                    MarketId = m.MarketId,
                    MarketNo = m.MarketNo,
                    MarketName = m.MarketName,

                    Description = m.Description,
                    PosterUrl = m.PosterUrl,
                    ContactEmail = m.ContactEmail,

                    StartDate = m.StartDate,
                    EndDate = m.EndDate,

                    ApplicationStartDate = m.ApplicationStartDate,
                    ApplicationEndDate = m.ApplicationEndDate,

                    City = m.City,
                    District = m.District,
                    Address = m.Address,

                    BoothFee = m.BoothFee,
                    BoothLimit = m.BoothLimit,

                    RecruitmentRequirements = m.RecruitmentRequirements,
                    BoothLayoutUrl = m.BoothLayoutUrl,
                    BoothWidth = m.BoothWidth,
                    BoothDepth = m.BoothDepth,

                    // 攤位安排階段
                    BoothAssignmentStartedAt = m.BoothAssignmentStartedAt,
                    BoothAssignmentPublishedAt = m.BoothAssignmentPublishedAt,

                    Status = m.Status,
                    ReviewStatus = m.ReviewStatus,
                    ReviewNote = m.ReviewNote,
                    CorrectionDeadline = m.CorrectionDeadline,

                    CreatedTime = m.CreatedTime,
                    UpdatedTime = m.UpdatedTime,
                    SubmittedTime = m.SubmittedTime,
                    ReviewedTime = m.ReviewedTime
                })
                .FirstOrDefaultAsync();

            // 2. 找不到市集就回傳 null
            if (market == null)
                return null;

            // 3. 取得市集招募類別
            market.CategoryIds = await _context.MarketCategories
                .AsNoTracking()
                .Where(mc => mc.MarketId == marketId)
                .Select(mc => mc.CategoryId)
                .ToListAsync();

            // 4. 取得每日活動時間
            market.Schedules = await _context.MarketSchedules
                .AsNoTracking()
                .Where(ms => ms.MarketId == marketId)
                .OrderBy(ms => ms.ScheduleDate)
                .Select(ms => new OrganizerMarketScheduleDTO
                {
                    ScheduleDate = ms.ScheduleDate,
                    StartTime = ms.StartTime,
                    EndTime = ms.EndTime
                })
                .ToListAsync();

            // 5. 取得攤位編號
            market.BoothNumbers = await _context.MarketBooths
                .AsNoTracking()
                .Where(mb => mb.MarketId == marketId)
                .OrderBy(mb => mb.BoothNumber)
                .Select(mb => mb.BoothNumber)
                .ToListAsync();

            // 6. 取得攤位詳細資訊（包含分配狀態及攤商名稱）
            market.Booths = await (
                from mb in _context.MarketBooths.AsNoTracking()

                join va in _context.VendorApplications.AsNoTracking()
                    on mb.VendorApplicationId equals (int?)va.VendorApplicationId
                    into applicationGroup

                from va in applicationGroup.DefaultIfEmpty()

                join v in _context.Vendors.AsNoTracking()
                    on va.VendorId equals v.VendorId
                    into vendorGroup

                from v in vendorGroup.DefaultIfEmpty()

                where mb.MarketId == marketId

                orderby mb.BoothNumber

                select new OrganizerMarketBoothDTO
                {
                    MarketBoothId = mb.MarketBoothId,
                    BoothNumber = mb.BoothNumber,
                    VendorApplicationId = mb.VendorApplicationId,
                    VendorName = v != null ? v.VendorName : null
                }
            ).ToListAsync();

            // 7. 回傳完整資料
            return market;
        }


        // 更新市集攤位編號
        public async Task<bool> UpdateMarketBoothsAsync(
    int organizerId,
    int marketId,
    OrganizerMarketBoothsUpdateDTO dto)
        {
            // 1. 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.ReadCommitted);

            // 2. 取得這場市集專用的交易鎖
            var lockResults = await _context.Database
                .SqlQueryRaw<int>(
                    """
            DECLARE @result INT;

            EXEC @result = sp_getapplock
                @Resource = {0},
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            SELECT @result AS Value;
            """,
                    $"MarketBoothConfig_{marketId}")
                .ToListAsync();

            int lockResult = lockResults.Single();

            if (lockResult < 0)
            {
                throw new InvalidOperationException(
                    "目前有其他操作正在修改攤位配置，請稍後再試");
            }

            // 3. 取得鎖後，確認市集歸屬及最新狀態
            Market? market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return false;

            // 4. 已開始安排攤位後，禁止修改攤位編號
            if (market.BoothAssignmentStartedAt != null)
            {
                throw new InvalidOperationException(
                    "已開始安排攤位，攤位編號已鎖定，無法新增、刪除或修改");
            }

            // 5. 確認市集審核狀態
            if (market.ReviewStatus != 0 &&
                market.ReviewStatus != 1 &&
                market.ReviewStatus != 2 &&
                market.ReviewStatus != 3)
            {
                throw new InvalidOperationException(
                    "目前市集審核狀態不允許修改攤位編號");
            }

            // 以下接回原本的攤位編號驗證程式碼

            // 2. 取得傳入的攤位編號
            List<string> boothNumbers = dto.BoothNumbers ?? new();

            // 3. 驗證攤位編號
            if (boothNumbers.Any(n => string.IsNullOrWhiteSpace(n)))
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException("攤位編號不可空白");

            List<string> normalizedNumbers = boothNumbers
                .Select(n => n.Trim())
                .ToList();

            if (normalizedNumbers.Distinct(
                StringComparer.OrdinalIgnoreCase).Count()
                != normalizedNumbers.Count)
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException("攤位編號不可重複");
            }

            // 4. 驗證攤位名額
            if (normalizedNumbers.Count > 0 &&
                (!market.BoothLimit.HasValue || market.BoothLimit <= 0))
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException("請先設定有效的攤位名額");
            }

            if (market.BoothLimit.HasValue &&
                normalizedNumbers.Count > market.BoothLimit.Value)
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException("攤位編號數量不可超過攤位名額");
            }

            // 6. 取得資料庫現有攤位
            List<MarketBooth> existingBooths = await _context.MarketBooths
                .Where(mb => mb.MarketId == marketId)
                .ToListAsync();

            // 7. 找出需要刪除的攤位
            List<MarketBooth> boothsToDelete = existingBooths
                .Where(mb => !normalizedNumbers.Contains(
                    mb.BoothNumber, StringComparer.OrdinalIgnoreCase))
                .ToList();

            // 8. 已分配攤商的攤位不可刪除
            if (boothsToDelete.Any(mb => mb.VendorApplicationId != null))
            {
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException("已分配給攤商的攤位不可刪除");
            }

            // 9. 刪除不再使用的攤位
            _context.MarketBooths.RemoveRange(boothsToDelete);

            // 10. 新增尚不存在的攤位
            foreach (string boothNumber in normalizedNumbers)
            {
                bool exists = existingBooths.Any(mb =>
                    string.Equals(
                        mb.BoothNumber,
                        boothNumber,
                        StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    _context.MarketBooths.Add(new MarketBooth
                    {
                        MarketId = marketId,
                        BoothNumber = boothNumber,
                        VendorApplicationId = null
                    });
                }
            }

            // 11. 更新修改時間
            market.UpdatedTime = TaiwanTime.Now;

            // 12. 儲存並提交交易
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }

        // 更新市集攤位配置圖
        public async Task<bool> UpdateMarketBoothLayoutAsync(
    int organizerId,
    int marketId,
    OrganizerMarketBoothLayoutUpdateDTO dto)
        {
            // 1. 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.ReadCommitted);

            // 2. 取得這場市集專用的交易鎖
            var lockResults = await _context.Database
                .SqlQueryRaw<int>(
                    """
            DECLARE @result INT;

            EXEC @result = sp_getapplock
                @Resource = {0},
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            SELECT @result AS Value;
            """,
                    $"MarketBoothConfig_{marketId}")
                .ToListAsync();

            int lockResult = lockResults.Single();

            if (lockResult < 0)
            {
                throw new InvalidOperationException(
                    "目前有其他操作正在修改攤位配置，請稍後再試");
            }

            // 3. 取得鎖後，確認市集歸屬及最新狀態
            Market? market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return false;

            // 4. 已開始安排攤位後，禁止修改配置圖
            if (market.BoothAssignmentStartedAt != null)
            {
                throw new InvalidOperationException(
                    "已開始安排攤位，攤位配置圖已鎖定，無法更換或刪除");
            }

            // 5. 整理圖片路徑
            string? layoutUrl = dto.BoothLayoutUrl?.Trim();

            // 空字串視為移除圖片
            if (string.IsNullOrWhiteSpace(layoutUrl))
                layoutUrl = null;

            // 6. 更新配置圖
            market.BoothLayoutUrl = layoutUrl;
            market.UpdatedTime = TaiwanTime.Now;

            // 7. 儲存並提交交易
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }

        // 送出市集審核
        public async Task<Market?> SubmitMarketAsync(
    int organizerId,
    int marketId)
        {
            // 1. 只查詢目前主辦方自己的市集
            Market? market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return null;

            // 2. 只有草稿或退回修改狀態可以送審
            if (market.ReviewStatus != 0 && market.ReviewStatus != 2)
            {
                throw new InvalidOperationException(
                    "只有草稿或退回修改狀態的市集可以送出審核");
            }

            // 3. 驗證必填欄位
            List<string> errors = new();

            if (string.IsNullOrWhiteSpace(market.MarketName))
                errors.Add("請輸入市集名稱");

            if (string.IsNullOrWhiteSpace(market.Description))
                errors.Add("請輸入市集介紹");

            if (string.IsNullOrWhiteSpace(market.PosterUrl))
                errors.Add("請上傳市集海報");

            if (string.IsNullOrWhiteSpace(market.ContactEmail))
                errors.Add("請輸入聯絡 Email");
            else if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                .IsValid(market.ContactEmail))
                errors.Add("聯絡 Email 格式不正確");

            if (string.IsNullOrWhiteSpace(market.City))
                errors.Add("請選擇城市");

            if (string.IsNullOrWhiteSpace(market.District))
                errors.Add("請選擇行政區");

            if (string.IsNullOrWhiteSpace(market.Address))
                errors.Add("請輸入活動地址");

            if (string.IsNullOrWhiteSpace(market.RecruitmentRequirements))
                errors.Add("請輸入攤商招募條件");

            if (market.BoothFee == null || market.BoothFee < 0)
                errors.Add("請輸入有效的攤位費");

            if (market.BoothLimit == null || market.BoothLimit <= 0)
                errors.Add("攤位名額必須大於 0");

            if (market.BoothWidth == null || market.BoothWidth <= 0)
                errors.Add("請輸入有效的攤位寬度");

            if (market.BoothDepth == null || market.BoothDepth <= 0)
                errors.Add("請輸入有效的攤位深度");

            // 4. 驗證活動日期
            if (market.StartDate == null || market.EndDate == null)
            {
                errors.Add("請填寫完整活動日期");
            }
            else if (market.StartDate > market.EndDate)
            {
                errors.Add("活動開始日期不可晚於結束日期");
            }

            // 5. 驗證報名日期
            if (market.ApplicationStartDate == null ||
                market.ApplicationEndDate == null)
            {
                errors.Add("請填寫完整報名日期");
            }
            else if (market.ApplicationStartDate > market.ApplicationEndDate)
            {
                errors.Add("報名開始日期不可晚於結束日期");
            }

            // 6. 報名結束日期不可晚於活動開始日期
            if (market.ApplicationEndDate.HasValue &&
                market.StartDate.HasValue &&
                market.ApplicationEndDate.Value.Date >
                market.StartDate.Value.Date)
            {
                errors.Add("報名結束日期不可晚於活動開始日期");
            }

            // 7. 驗證至少選擇一個招募類別
            bool hasCategory = await _context.MarketCategories
                .AnyAsync(mc => mc.MarketId == marketId);

            if (!hasCategory)
            {
                errors.Add("請至少選擇一個招募類別");
            }

            // 8. 取得每日活動時間
            var schedules = await _context.MarketSchedules
                .AsNoTracking()
                .Where(ms => ms.MarketId == marketId)
                .ToListAsync();

            // 9. 驗證每日活動時間
            if (market.StartDate.HasValue &&
                market.EndDate.HasValue &&
                market.StartDate.Value.Date <= market.EndDate.Value.Date)
            {
                DateOnly startDate =
                    DateOnly.FromDateTime(market.StartDate.Value);

                DateOnly endDate =
                    DateOnly.FromDateTime(market.EndDate.Value);

                // 計算活動總天數
                int totalDays = endDate.DayNumber - startDate.DayNumber + 1;

                // 檢查是否有超出活動期間的日期
                if (schedules.Any(s =>
                    s.ScheduleDate < startDate ||
                    s.ScheduleDate > endDate))
                {
                    errors.Add("每日活動時間不可超出市集活動日期");
                }

                // 檢查每天的開始與結束時間
                if (schedules.Any(s => s.StartTime >= s.EndTime))
                {
                    errors.Add("每日活動結束時間必須晚於開始時間");
                }

                // 檢查是否有重複日期
                if (schedules.Select(s => s.ScheduleDate)
                    .Distinct().Count() != schedules.Count)
                {
                    errors.Add("同一日期不可重複設定活動時間");
                }

                // 檢查活動日期是否都有設定時間
                int scheduledDays = schedules
                    .Where(s =>
                        s.ScheduleDate >= startDate &&
                        s.ScheduleDate <= endDate)
                    .Select(s => s.ScheduleDate)
                    .Distinct()
                    .Count();

                if (scheduledDays != totalDays)
                {
                    errors.Add("請設定活動期間內每一天的活動時間");
                }
            }

            // 10. 取得已建立的攤位編號數量
            int boothCount = await _context.MarketBooths
                .CountAsync(mb => mb.MarketId == marketId);

            // 11. 驗證攤位編號數量
            if (market.BoothLimit.HasValue &&
                boothCount > market.BoothLimit.Value)
            {
                errors.Add("已建立的攤位編號數量不可超過攤位名額");
            }

            //  有錯誤就不送審
            if (errors.Count > 0)
                throw new System.ComponentModel.DataAnnotations
                    .ValidationException(string.Join("；", errors));

            // 送審時扣除刊登額度，重新送審則沿用原扣除紀錄
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // 以主辦方為單位取得交易鎖
                // 同一主辦方的送審交易必須依序執行
                var lockResults = await _context.Database
    .SqlQueryRaw<int>(
        """
        DECLARE @result INT;

        EXEC @result = sp_getapplock
            @Resource = {0},
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 10000;

        SELECT @result AS Value;
        """,
        $"MarketSubmission_Organizer_{organizerId}")
    .ToListAsync();

                int lockResult = lockResults.Single();

                if (lockResult < 0)
                {
                    throw new InvalidOperationException(
                        "目前有其他市集正在送審，請稍後再試");
                }

                DateTime now = TaiwanTime.Now;

                // 在交易內重新取得市集最新狀態
                await _context.Entry(market).ReloadAsync();

                if (market.ReviewStatus != 0 && market.ReviewStatus != 2)
                {
                    throw new InvalidOperationException(
                        "只有草稿或退回修改狀態的市集可以送出審核");
                }

                // 查詢這場市集尚未歸還的刊登額度使用紀錄
                var activeUsages = await _context.ListingCreditUsages
                    .Where(u =>
                        u.MarketId == marketId &&
                        u.ReturnedTime == null)
                    .ToListAsync();

                if (activeUsages.Count > 1)
                {
                    throw new InvalidOperationException(
                        "此市集存在重複的刊登額度使用紀錄，請聯絡平台人員");
                }

                if (market.ReviewStatus == 2)
                {
                    // 退回修改：檢查本次補件期限
                    if (!market.CorrectionDeadline.HasValue)
                    {
                        throw new InvalidOperationException(
                            "此市集缺少補件截止時間，請聯絡平台人員");
                    }

                    if (now >= market.CorrectionDeadline.Value)
                    {
                        throw new System.ComponentModel.DataAnnotations
                            .ValidationException(
                                "已超過 7 天補件期限，無法重新送審");
                    }

                    // 必須已有原本扣除、且尚未歸還的額度
                    if (activeUsages.Count != 1)
                    {
                        throw new InvalidOperationException(
                            "找不到此市集原本的刊登額度使用紀錄，請聯絡平台人員");
                    }

                    // 確認原扣除紀錄確實屬於這位主辦方的購買方案
                    bool belongsToOrganizer =
                        await _context.ListingPlanPurchases.AnyAsync(p =>
                            p.PurchaseId == activeUsages[0].PurchaseId &&
                            p.OrganizerId == organizerId);

                    if (!belongsToOrganizer)
                    {
                        throw new InvalidOperationException(
                            "刊登額度使用紀錄與主辦方不符，請聯絡平台人員");
                    }

                    // 重新送審：不新增 ListingCreditUsage
                }
                else
                {
                    // 草稿首次送審，不應已有尚未歸還的使用紀錄
                    if (activeUsages.Count > 0)
                    {
                        throw new InvalidOperationException(
                            "此市集已有刊登額度使用紀錄，請聯絡平台人員");
                    }

                    // 找出目前已付款、已生效、尚未到期的購買方案
                    //ExpireDate 為最後可使用日期，包含當天
                    DateTime today = now.Date;
                    DateTime tomorrow = today.AddDays(1);
                    var purchases = await _context.ListingPlanPurchases
                        .Where(p =>
                            p.OrganizerId == organizerId &&
                            p.PaymentId != null &&
                            p.StartDate < tomorrow &&
                            p.ExpireDate >= today)
                        .OrderBy(p => p.ExpireDate)
                        .ThenBy(p => p.PurchaseId)
                        .ToListAsync();

                    int? selectedPurchaseId = null;

                    foreach (var purchase in purchases)
                    {
                        var plan = await _context.ListingPlans
                            .FirstOrDefaultAsync(p =>
                                p.ListingPlanId == purchase.ListingPlanId);

                        if (plan == null)
                            continue;

                        // 已歸還的紀錄不再占用額度
                        int usedCredits = await _context.ListingCreditUsages
                            .CountAsync(u =>
                                u.PurchaseId == purchase.PurchaseId &&
                                u.ReturnedTime == null);

                        if (usedCredits < plan.ListingQuota)
                        {
                            selectedPurchaseId = purchase.PurchaseId;
                            break;
                        }
                    }

                    if (!selectedPurchaseId.HasValue)
                    {
                        throw new System.ComponentModel.DataAnnotations
                            .ValidationException(
                                "刊登額度不足，請先購買有效的刊登方案");
                    }

                    // 首次送審：立即扣除一次刊登額度
                    _context.ListingCreditUsages.Add(
                        new ListingCreditUsage
                        {
                            MarketId = marketId,
                            PurchaseId = selectedPurchaseId.Value,
                            UsedTime = now,
                            ReturnedTime = null,
                            ReturnReason = null
                        });
                }

                // 更新市集為待審核
                market.ReviewStatus = 1;
                market.SubmittedTime = now;
                market.ReviewNote = null;
                market.UpdatedTime = now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return market;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // 主辦方自行上架或下架市集
        public async Task<(int Code, string Message)> ChangePublishStatusAsync(
            int organizerId,
            int marketId,
            bool publish)
        {
            // 明確取得台灣今天的日期
            TimeZoneInfo taiwanTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");

            DateTime taiwanNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow, taiwanTimeZone);

            DateTime taiwanToday = taiwanNow.Date;

            // 先檢查市集是否存在及歸屬
            var market = await _context.Markets
                .AsNoTracking()
                .Where(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId)
                .Select(m => new
                {
                    m.Status,
                    m.ReviewStatus,
                    m.EndDate
                })
                .FirstOrDefaultAsync();

            if (market == null)
                return (404, "找不到此市集");

            // 必須已審核通過
            if (market.ReviewStatus != 3)
                return (409, "只有審核通過的市集可以上下架");

            // 沒有結束日期，或活動已結束，不允許上下架
            if (!market.EndDate.HasValue ||
                market.EndDate.Value < taiwanToday)
            {
                return (409, "活動已過期或缺少結束日期，無法上下架");
            }

            if (publish)
            {
                // 重新上架：只能從 Status 2 改為 1
                if (market.Status != 2)
                    return (409, "只有自行下架的市集可以重新上架");

                int affectedRows = await _context.Markets
                    .Where(m =>
                        m.MarketId == marketId &&
                        m.OrganizerId == organizerId &&
                        m.ReviewStatus == 3 &&
                        m.Status == 2 &&
                        m.EndDate.HasValue &&
                        m.EndDate.Value >= taiwanToday)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(m => m.Status, 1)
                        .SetProperty(m => m.UpdatedTime, taiwanNow));

                if (affectedRows == 0)
                    return (409, "市集狀態或活動日期已變更，請重新整理後再試");

                return (200, "市集已重新上架");
            }
            else
            {
                // 自行下架：只能從 Status 1 改為 2
                if (market.Status != 1)
                    return (409, "只有已上架的市集可以下架");

                int affectedRows = await _context.Markets
                    .Where(m =>
                        m.MarketId == marketId &&
                        m.OrganizerId == organizerId &&
                        m.ReviewStatus == 3 &&
                        m.Status == 1 &&
                        m.EndDate.HasValue &&
                        m.EndDate.Value >= taiwanToday)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(m => m.Status, 2)
                        .SetProperty(m => m.UpdatedTime, taiwanNow));

                if (affectedRows == 0)
                    return (409, "市集狀態或活動日期已變更，請重新整理後再試");

                return (200, "市集已下架");
            }
        }









        // 生成市集編號，格式為 MKT00000001、MKT00000002、...
        private async Task<string> GenerateMarketNoAsync()
        {
            var result = await _context.Database
                .SqlQueryRaw<long>(
                    "SELECT NEXT VALUE FOR dbo.SeqMarketNo AS Value"
                )
                .ToListAsync();

            long serial = result.Single();

            return $"MKT{serial:D8}";
        }
    }
}