using prjMarketPie.Helpers;

using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class OrganizerApplicationService
    {
        private readonly MarketpiedbContext _context;
        private readonly NotificationService _notificationService;

        public OrganizerApplicationService(MarketpiedbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // 查詢指定主辦方的攤商報名資料
        public async Task<List<OrganizerApplicationListDTO>>
            GetApplicationsAsync(int organizerId, int? marketId = null)
        {
            var query =
                from application in _context.VendorApplications.AsNoTracking()
                join market in _context.Markets.AsNoTracking()
                    on application.MarketId equals market.MarketId
                join vendor in _context.Vendors.AsNoTracking()
                    on application.VendorId equals vendor.VendorId
                join category in _context.Categories.AsNoTracking()
                    on application.CategoryId equals category.CategoryId

                // 付款紀錄可能不存在，使用 LEFT JOIN
                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals (int?)payment.PaymentId
                    into paymentGroup
                from payment in paymentGroup.DefaultIfEmpty()

                    // 只允許查詢這位主辦方的市集
                where market.OrganizerId == organizerId

                select new OrganizerApplicationListDTO
                {
                    Id = application.VendorApplicationId,
                    ApplicationNo = application.ApplicationNo,

                    MarketId = market.MarketId,
                    MarketName = market.MarketName,

                    VendorId = vendor.VendorId,
                    VendorName = vendor.VendorName,
                    VendorLogoUrl = vendor.LogoImage,

                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,

                    ReviewStatus = application.ReviewStatus,
                    IsRead = application.IsRead,
                    CreatedTime = application.CreatedTime,

                    PaymentId = application.PaymentId,
                    PaymentStatus = payment == null
                        ? null
                        : (int?)payment.PaymentStatus,

                    BoothNumber = application.BoothNumber
                };

            // 可選：指定某一場市集
            if (marketId.HasValue)
            {
                query = query.Where(a => a.MarketId == marketId.Value);
            }

            return await query
                .OrderByDescending(a => a.CreatedTime)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        // 查詢指定主辦方的攤商報名資料明細
        public async Task<OrganizerApplicationDetailDTO?> GetApplicationByIdAsync(
            int organizerId,
            int applicationId)
        {
           OrganizerApplicationDetailDTO? detail = await (
               from application in _context.VendorApplications.AsNoTracking()

                join market in _context.Markets.AsNoTracking()
                    on application.MarketId equals market.MarketId

                join vendor in _context.Vendors.AsNoTracking()
                    on application.VendorId equals vendor.VendorId

                join category in _context.Categories.AsNoTracking()
                    on application.CategoryId equals category.CategoryId

                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals (int?)payment.PaymentId
                    into paymentGroup
                from payment in paymentGroup.DefaultIfEmpty()

                where application.VendorApplicationId == applicationId
                      && market.OrganizerId == organizerId

                select new OrganizerApplicationDetailDTO
                {
                    Id = application.VendorApplicationId,
                    ApplicationNo = application.ApplicationNo,

                    MarketId = market.MarketId,
                    MarketName = market.MarketName,
                    MarketNo = market.MarketNo,
                    MarketStartDate = market.StartDate,
                    MarketEndDate = market.EndDate,
                    MarketAddress = (market.City ?? "") +
                (market.District ?? "") +
                (market.Address ?? ""),
                    MarketBoothFee = market.BoothFee,

                    VendorId = vendor.VendorId,
                    VendorName = vendor.VendorName,
                    VendorLogoUrl = vendor.LogoImage,
                    ContactName = vendor.ContactName,
                    ContactPhone = vendor.ContactPhone,
                    Email = vendor.Email,
                    VendorDescription = vendor.Description,
                    VendorWeb = vendor.VendorWeb,

                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,

                    ProductDescription = application.ProductDescription,
                    NeedElectricity = application.NeedElectricity,
                    ElectricityNote = application.ElectricityNote,
                    SpecialRequest = application.SpecialRequest,

                    ReviewStatus = application.ReviewStatus,
                    ReviewNote = application.ReviewNote,
                    ReviewTime = application.ReviewTime,
                    IsRead = application.IsRead,

                    PaymentId = application.PaymentId,
                    PaymentStatus = payment == null
                        ? null
                        : (int?)payment.PaymentStatus,
                    PaidTime = payment == null
                        ? null
                        : payment.PaidTime,

                    BoothNumber = application.BoothNumber,

                    CreatedTime = application.CreatedTime,
                    UpdatedTime = application.UpdatedTime,

                    // 暫時存放原始快照 JSON
                    SnapshotJson = application.SubmittedSnapshot
                }
                       ).FirstOrDefaultAsync();

            // 找不到報名，或不屬於目前主辦方
            if (detail == null)
                return null;

            detail.Snapshot = ApplicationSnapshotService.ToDto(
    detail.SnapshotJson,
    documentTypeId =>
        $"/api/organizer/applications/{detail.Id}/documents/{documentTypeId}/file"
);

            return detail;
        }



        // 將指定報名標記為已讀
        public async Task<bool> MarkAsReadAsync(
            int organizerId,
            int applicationId)
        {
            // 只查詢目前主辦方所屬市集的報名
            VendorApplication? application =
                await (
                    from a in _context.VendorApplications
                    join m in _context.Markets
                        on a.MarketId equals m.MarketId
                    where a.VendorApplicationId == applicationId
                          && m.OrganizerId == organizerId
                    select a
                ).FirstOrDefaultAsync();

            // 找不到或不屬於此主辦方
            if (application == null)
                return false;

            // 已讀過就不需要再次更新
            if (application.IsRead)
                return true;

            application.IsRead = true;
            await _context.SaveChangesAsync();

            return true;
        }


        // 審核指定報名
        public async Task<OrganizerApplicationReviewResult> ReviewApplicationAsync(
            int organizerId,
            int applicationId,
            OrganizerApplicationReviewDTO dto)
        {
            // 1. 驗證審核狀態
            if (dto.ReviewStatus != 1 && dto.ReviewStatus != 2)
                return OrganizerApplicationReviewResult.InvalidReviewNote;

            string? reviewNote = dto.ReviewNote?.Trim();

            // 2. 審核不通過時，備註必填
            if (dto.ReviewStatus == 2 &&
                string.IsNullOrWhiteSpace(reviewNote))
            {
                return OrganizerApplicationReviewResult.InvalidReviewNote;
            }

            if (reviewNote?.Length > 200)
                return OrganizerApplicationReviewResult.InvalidReviewNote;

            // 3. 使用交易，避免同時審核造成名額超收
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // 4. 查詢報名，並驗證市集所有權
            var data = await (
                from application in _context.VendorApplications
                join market in _context.Markets
                    on application.MarketId equals market.MarketId
                join vendor in _context.Vendors
                    on application.VendorId equals vendor.VendorId
                where application.VendorApplicationId == applicationId
                      && market.OrganizerId == organizerId
                select new
                {
                    Application = application,
                    Market = market,
                    Vendor=vendor
                }
            ).FirstOrDefaultAsync();

            if (data == null)
                return OrganizerApplicationReviewResult.NotFound;

            // 5. 只能審核待審核的報名
            if (data.Application.ReviewStatus != 0)
                return OrganizerApplicationReviewResult.AlreadyReviewed;

            // 6. 審核通過時，檢查攤位名額
            if (dto.ReviewStatus == 1)
            {
                int? boothLimit = data.Market.BoothLimit;

                if (boothLimit == null || boothLimit <= 0)
                    return OrganizerApplicationReviewResult.BoothLimitReached;

                int approvedCount =
    await _context.VendorApplications.CountAsync(a =>
        a.MarketId == data.Market.MarketId &&
        a.ReviewStatus == 1 &&
        !_context.Payments.Any(p =>
            p.PaymentId == a.PaymentId &&
            p.PaymentStatus == 2));

                if (approvedCount >= boothLimit.Value)
                    return OrganizerApplicationReviewResult.BoothLimitReached;
            }

            // 7. 更新審核資料
            data.Application.ReviewStatus = dto.ReviewStatus;
            data.Application.ReviewNote = reviewNote;
            DateTime now = TaiwanTime.Now;
            data.Application.ReviewTime = now;
            //TODO:UpdatedTime是指攤商報名資料的更新時間，還是這筆資料的更新時間，待確認。

            data.Application.UpdatedTime = now;

            // 8. 即時發送小鈴鐺通知給攤商帳號
            List<int> recipient = new List<int> { data.Vendor.AccountId };
            if (dto.ReviewStatus == 1)//審核通過
            {
                DateTime? deadline = PaymentDeadlineService.GetDeadline(now, data.Market.StartDate);
                string deadlineText = deadline.HasValue
                    ? PaymentDeadlineService.FormatDeadline(deadline.Value)
                    : "規定期限";
                string title = "報名審核通過，請於期限內繳費：" + data.Market.MarketName;
                string content = $"你報名的「{data.Market.MarketName}」已審核通過，請於 {deadlineText}前完成攤位費繳費，逾期視同報名失敗。";

                _notificationService.Add(recipient, NotificationService.TypePaymentReminder, null, data.Market.MarketId, title, content);
            }
            else if (dto.ReviewStatus == 2) // 審核未通過
            {
                string title = "報名審核未通過："+data.Market.MarketName;
                string noteText = !string.IsNullOrWhiteSpace(reviewNote)
                    ? $" 審核備註：{reviewNote}" : "";
                string content = $"很抱歉，你報名的「{data.Market.MarketName}」未通過審核。{noteText}";

                _notificationService.Add(recipient, NotificationService.TypeApplicationRejected, null, data.Market.MarketId, title, content);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return OrganizerApplicationReviewResult.Success;
        }



    }
}
