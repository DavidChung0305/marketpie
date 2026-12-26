using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using System.Data;

namespace prjMarketPie.Services
{
    public class OrganizerBoothAssignmentService
    {
        private readonly MarketpiedbContext _context;

        public OrganizerBoothAssignmentService(
            MarketpiedbContext context)
        {
            _context = context;
        }

        // 取得市集攤位安排資料
        public async Task<OrganizerBoothAssignmentDTO?> GetAssignmentAsync(
            int marketId,
            int organizerId)
        {
            // 1. 取得市集，確認屬於目前主辦方
            var market = await _context.Markets
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return null;

            // 2. 取得這場市集的攤位
            var booths = await _context.MarketBooths
                .AsNoTracking()
                .Where(b => b.MarketId == marketId)
                .OrderBy(b => b.BoothNumber)
                .Select(b => new BoothAssignmentItemDTO
                {
                    MarketBoothId = b.MarketBoothId,
                    BoothNumber = b.BoothNumber,
                    VendorApplicationId = b.VendorApplicationId
                })
                .ToListAsync();

            // 3. 取得審核通過且已付款的攤商
            var vendors = await (
                from application in _context.VendorApplications.AsNoTracking()
                join vendor in _context.Vendors.AsNoTracking()
                    on application.VendorId equals vendor.VendorId
                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals (int?)payment.PaymentId
                join category in _context.Categories.AsNoTracking()
                    on application.CategoryId equals category.CategoryId
                where application.MarketId == marketId
                    && application.ReviewStatus == 1
                    && payment.PaymentStatus == 1
                orderby application.ApplicationNo
                select new BoothAssignmentVendorDTO
                {
                    ApplicationId = application.VendorApplicationId,
                    ApplicationNo = application.ApplicationNo,

                    VendorId = vendor.VendorId,
                    VendorName = vendor.VendorName,
                    VendorLogoUrl = vendor.LogoImage,

                    CategoryName = category.CategoryName,

                    NeedElectricity = application.NeedElectricity,
                    ElectricityNote = application.ElectricityNote,
                    SpecialRequest = application.SpecialRequest
                }
            ).ToListAsync();

            // 4. 組合回傳資料
            return new OrganizerBoothAssignmentDTO
            {
                MarketId = market.MarketId,
                MarketName = market.MarketName,
                StartDate = market.StartDate ?? DateTime.MinValue,
                EndDate = market.EndDate ?? DateTime.MinValue,
                Address = $"{market.City}{market.District}{market.Address}",
                BoothLayoutUrl = market.BoothLayoutUrl,

                // 攤位安排狀態
                BoothAssignmentStartedAt = market.BoothAssignmentStartedAt,
                BoothAssignmentPublishedAt = market.BoothAssignmentPublishedAt,

                Booths = booths,
                Vendors = vendors
            };
        }

        // 儲存市集攤位安排資料
        public async Task<(bool Success, string Message)> SaveAssignmentsAsync(
    int marketId,
    int organizerId,
    SaveBoothAssignmentsDTO dto)
        {
            // 1. 驗證市集是否屬於目前主辦方
            var market = await _context.Markets
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return (false, "找不到此市集或沒有操作權限");

            // 尚未確認開始安排攤位，不允許儲存草稿
            if (market.BoothAssignmentStartedAt == null)
            {
                return (false, "尚未開始安排攤位，請先完成攤位配置並確認開始安排");
            }

            // 已正式公布，不允許再修改攤商安排
            if (market.BoothAssignmentPublishedAt != null)
            {
                return (false, "攤位安排已正式公布，無法再修改");
            }

            if (dto.Assignments == null)
                return (false, "請提供攤位安排資料");

            // 2. 檢查重複攤位 ID
            var submittedBoothIds = dto.Assignments
                .Select(a => a.MarketBoothId)
                .ToList();

            if (submittedBoothIds.Count != submittedBoothIds.Distinct().Count())
                return (false, "攤位資料不可重複");

            // 3. 取得這場市集的全部攤位
            var marketBooths = await _context.MarketBooths
                .Where(b => b.MarketId == marketId)
                .ToListAsync();

            var actualBoothIds = marketBooths
                .Select(b => b.MarketBoothId)
                .ToHashSet();

            // 必須提交整場市集的全部攤位
            if (submittedBoothIds.Count != actualBoothIds.Count ||
                submittedBoothIds.Any(id => !actualBoothIds.Contains(id)))
            {
                return (false, "攤位資料不完整或包含不屬於此市集的攤位");
            }

            // 4. 取得有安排的報名 ID
            var assignedApplicationIds = dto.Assignments
                .Where(a => a.VendorApplicationId.HasValue)
                .Select(a => a.VendorApplicationId!.Value)
                .ToList();

            if (assignedApplicationIds.Any(id => id <= 0))
                return (false, "攤商報名 ID 不正確");

            // 同一位攤商不可出現在兩個攤位
            if (assignedApplicationIds.Count != assignedApplicationIds.Distinct().Count())
                return (false, "同一位攤商不可重複安排攤位");

            // 5. 驗證攤商的報名與付款資格
            var eligibleApplicationIds = await (
                from application in _context.VendorApplications.AsNoTracking()
                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals (int?)payment.PaymentId
                where application.MarketId == marketId
                    && application.ReviewStatus == 1
                    && payment.PaymentStatus == 1
                select application.VendorApplicationId
            ).ToListAsync();

            var eligibleIdSet = eligibleApplicationIds.ToHashSet();

            if (assignedApplicationIds.Any(id => !eligibleIdSet.Contains(id)))
                return (false, "包含未審核通過、未付款或不屬於此市集的攤商");

            // 6. 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync();

            try
            {
                var assignmentMap = dto.Assignments.ToDictionary(
                    a => a.MarketBoothId,
                    a => a.VendorApplicationId
                );

                // 更新 MarketBooths
                foreach (var booth in marketBooths)
                {
                    booth.VendorApplicationId =
                        assignmentMap[booth.MarketBoothId];
                }

                // 7. 同步 VendorApplications.BoothNumber
                var applications = await _context.VendorApplications
                    .Where(a => a.MarketId == marketId)
                    .ToListAsync();

                // 先清空此市集原有的攤位編號
                foreach (var application in applications)
                {
                    application.BoothNumber = null;
                }

                // 再填入新的攤位編號
                var applicationMap = applications.ToDictionary(
                    a => a.VendorApplicationId
                );

                foreach (var booth in marketBooths)
                {
                    if (booth.VendorApplicationId is int applicationId)
                    {
                        applicationMap[applicationId].BoothNumber =
                            booth.BoothNumber;
                    }
                }

                // 8. 同一交易內儲存
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, "攤位安排已成功儲存");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // 開始市集攤位安排
        public async Task<(bool Success, string Message)> StartAssignmentAsync(
    int marketId,
    int organizerId)
        {
            // 1. 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.ReadCommitted);

            // 2. 取得這場市集專用的交易鎖
            // 後續所有修改攤位配置的 API 都必須使用相同 Resource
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
                return (false, "目前有其他操作正在修改攤位配置，請稍後再試");

            // 3. 取得鎖後，重新查詢最新市集狀態及歸屬
            var market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return (false, "找不到此市集或沒有操作權限");

            // 4. 確認目前狀態
            if (market.BoothAssignmentPublishedAt != null)
                return (false, "攤位安排已正式公布，不可重新開始");

            if (market.BoothAssignmentStartedAt != null)
                return (false, "此市集已開始安排攤位");

            // 5. 檢查攤位配置圖
            if (string.IsNullOrWhiteSpace(market.BoothLayoutUrl))
                return (false, "請先上傳攤位配置圖");

            // 6. 檢查攤位名額
            if (market.BoothLimit == null || market.BoothLimit <= 0)
                return (false, "請先設定有效的攤位名額");

            // 7. 取得攤位編號
            var boothNumbers = await _context.MarketBooths
                .AsNoTracking()
                .Where(b => b.MarketId == marketId)
                .Select(b => b.BoothNumber)
                .ToListAsync();

            // 8. 檢查攤位數量是否完整
            if (boothNumbers.Count != market.BoothLimit.Value)
                return (false,
                    $"攤位配置尚未完成，目前設定 {boothNumbers.Count} 個，" +
                    $"應設定 {market.BoothLimit.Value} 個");

            // 9. 檢查攤位編號是否合法
            if (boothNumbers.Any(n => string.IsNullOrWhiteSpace(n)))
                return (false, "攤位編號不可為空白");

            if (boothNumbers.Select(n => n.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() != boothNumbers.Count)
                return (false, "攤位編號不可重複");

            // 10. 正式進入攤位安排階段
            market.BoothAssignmentStartedAt = TaiwanTime.Now;

            await _context.SaveChangesAsync();

            // 11. 確認提交交易
            await transaction.CommitAsync();

            return (true, "已開始安排攤位，攤位配置圖與攤位編號將不可再修改");
        }

        // 正式公布市集攤位安排
        public async Task<(bool Success, string Message)> PublishAssignmentAsync(
            int marketId,
            int organizerId)
        {
            // 開始資料庫交易
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.ReadCommitted);

            // 取得這場市集專用的交易鎖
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
                return (false, "目前有其他操作正在處理攤位資料，請稍後再試");
            }

            // 1. 確認市集歸屬
            var market = await _context.Markets
                .FirstOrDefaultAsync(m =>
                    m.MarketId == marketId &&
                    m.OrganizerId == organizerId);

            if (market == null)
                return (false, "找不到此市集或沒有操作權限");

            // 2. 確認攤位安排階段
            if (market.BoothAssignmentStartedAt == null)
                return (false, "尚未開始安排攤位，無法正式公布");

            if (market.BoothAssignmentPublishedAt != null)
                return (false, "此市集的攤位安排已正式公布");

            // 3. 取得審核通過且已付款的攤商
            var eligibleApplicationIds = await (
                from application in _context.VendorApplications.AsNoTracking()
                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals (int?)payment.PaymentId
                where application.MarketId == marketId
                    && application.ReviewStatus == 1
                    && payment.PaymentStatus == 1
                select application.VendorApplicationId
            ).ToListAsync();

            if (eligibleApplicationIds.Count == 0)
                return (false, "目前沒有符合資格的已付款攤商，無法正式公布");

            // 4. 取得資料庫中已儲存的攤位安排
            var assignedApplicationIds = await _context.MarketBooths
                .AsNoTracking()
                .Where(b =>
                    b.MarketId == marketId &&
                    b.VendorApplicationId != null)
                .Select(b => b.VendorApplicationId!.Value)
                .ToListAsync();

            // 5. 同一位攤商不可重複安排
            if (assignedApplicationIds.Count !=
                assignedApplicationIds.Distinct().Count())
            {
                return (false, "同一位攤商不可重複安排攤位");
            }

            // 6. 已安排的攤商必須全部符合資格
            var eligibleIdSet = eligibleApplicationIds.ToHashSet();

            if (assignedApplicationIds.Any(id => !eligibleIdSet.Contains(id)))
            {
                return (false, "攤位安排包含未審核通過或未付款的攤商");
            }

            // 7. 所有符合資格的攤商都必須完成安排
            var assignedIdSet = assignedApplicationIds.ToHashSet();

            int unassignedCount = eligibleApplicationIds
                .Count(id => !assignedIdSet.Contains(id));

            if (unassignedCount > 0)
            {
                return (false,
                    $"尚有 {unassignedCount} 位已付款攤商未安排攤位，無法正式公布");
            }

            // 8. 正式公布
            market.BoothAssignmentPublishedAt = TaiwanTime.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "攤位安排已正式公布");
        }


    }
}