using prjMarketPie.Helpers;

using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class OrganizerDashboardService
    {
        private readonly MarketpiedbContext _context;
        private readonly ListingCreditService _listingCreditService;

        public OrganizerDashboardService(
            MarketpiedbContext context,
            ListingCreditService listingCreditService)
        {
            _context = context;
            _listingCreditService = listingCreditService;
        }

        // 取得主辦方 Dashboard 資料
        public async Task<OrganizerDashboardDTO> GetDashboardAsync(
            int organizerId)
        {
            DateTime today = TaiwanTime.Today;

            // 1. 取得目前主辦方的市集
            var markets = await _context.Markets
                .AsNoTracking()
                .Where(m => m.OrganizerId == organizerId)
                .Select(m => new
                {
                    m.MarketId,
                    m.MarketName,
                    m.StartDate,
                    m.EndDate,
                    m.ApplicationEndDate,
                    m.City,
                    m.District,
                    m.ReviewStatus,
                    m.BoothLimit,
                    m.BoothAssignmentPublishedAt
                })
                .ToListAsync();

            var marketIds = markets
                .Select(m => m.MarketId)
                .ToList();

            // 2. 統計待審核報名
            var pendingApplicationCount =
                await _context.VendorApplications
                    .AsNoTracking()
                    .CountAsync(a =>
                        marketIds.Contains(a.MarketId) &&
                        a.ReviewStatus == 0);

            // 3. 取得最近待審核報名（最多 5 筆）
            var pendingApplications = await (
                from application in
                    _context.VendorApplications.AsNoTracking()
                join market in _context.Markets.AsNoTracking()
                    on application.MarketId equals market.MarketId
                join vendor in _context.Vendors.AsNoTracking()
                    on application.VendorId equals vendor.VendorId
                join category in _context.Categories.AsNoTracking()
                    on application.CategoryId equals category.CategoryId
                where market.OrganizerId == organizerId
                    && application.ReviewStatus == 0
                orderby application.CreatedTime descending
                select new OrganizerDashboardApplicationDTO
                {
                    ApplicationId = application.VendorApplicationId,
                    VendorName = vendor.VendorName,
                    MarketName = market.MarketName,
                    CategoryName = category.CategoryName,
                    AppliedAt = application.CreatedTime
                }
            )
            .Take(5)
            .ToListAsync();

            // 4. 各市集的待審核報名數
            var pendingCounts = await _context.VendorApplications
                .AsNoTracking()
                .Where(a =>
                    marketIds.Contains(a.MarketId) &&
                    a.ReviewStatus == 0)
                .GroupBy(a => a.MarketId)
                .Select(g => new
                {
                    MarketId = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.MarketId, x => x.Count);

            // 5. 各市集審核通過的報名數
            var approvedCounts = await _context.VendorApplications
                .AsNoTracking()
                .Where(a =>
                    marketIds.Contains(a.MarketId) &&
                    a.ReviewStatus == 1)
                .GroupBy(a => a.MarketId)
                .Select(g => new
                {
                    MarketId = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.MarketId, x => x.Count);

            // 6. 各市集符合攤位安排資格的已付款攤商數
            // 與 OrganizerBoothAssignmentService 使用相同條件
            var paidCounts = await (
                from application in
                    _context.VendorApplications.AsNoTracking()
                join payment in _context.Payments.AsNoTracking()
                    on application.PaymentId equals
                        (int?)payment.PaymentId
                where marketIds.Contains(application.MarketId)
                    && application.ReviewStatus == 1
                    && payment.PaymentStatus == 1
                group application by application.MarketId into g
                select new
                {
                    MarketId = g.Key,
                    Count = g.Count()
                }
            ).ToDictionaryAsync(x => x.MarketId, x => x.Count);

            // 7. 各市集已安排攤位數
            var assignedCounts = await _context.MarketBooths
                .AsNoTracking()
                .Where(b =>
                    marketIds.Contains(b.MarketId) &&
                    b.VendorApplicationId != null)
                .GroupBy(b => b.MarketId)
                .Select(g => new
                {
                    MarketId = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.MarketId, x => x.Count);

            // 8. 組裝市集資料
            var marketDtos = markets.Select(m =>
                new OrganizerDashboardMarketDTO
                {
                    MarketId = m.MarketId,
                    MarketName = m.MarketName,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    ApplicationEndDate = m.ApplicationEndDate,
                    City = m.City,
                    District = m.District,
                    ReviewStatus = m.ReviewStatus,
                    BoothLimit = m.BoothLimit ?? 0,

                    PendingApplicationCount =
                        pendingCounts.GetValueOrDefault(m.MarketId),

                    ApprovedApplicationCount =
                        approvedCounts.GetValueOrDefault(m.MarketId),

                    PaidVendorCount =
                        paidCounts.GetValueOrDefault(m.MarketId),

                    AssignedBoothCount =
                        assignedCounts.GetValueOrDefault(m.MarketId),

                    BoothAssignmentDeadline =
                        m.StartDate?.Date.AddDays(-3),

                    BoothAssignmentCompleted =
                        m.BoothAssignmentPublishedAt != null
                })
                .ToList();

            // 9. 組裝 Dashboard
            return new OrganizerDashboardDTO
            {
                // 我的市集：排除草稿
                MarketCount = markets.Count(m =>
                    m.ReviewStatus != 0),

                PendingReviewMarketCount = markets.Count(m =>
                    m.ReviewStatus == 1),

                ReturnedMarketCount = markets.Count(m =>
                    m.ReviewStatus == 2),

                PendingApplicationCount = pendingApplicationCount,

                // 審核通過、尚未開始、有已付款攤商、尚未公布
                PendingBoothMarkets = marketDtos
                    .Where(m =>
                        m.ReviewStatus == 3 &&
                        m.StartDate.HasValue &&
                        m.StartDate.Value.Date >= today &&
                        m.PaidVendorCount > 0 &&
                        !m.BoothAssignmentCompleted)
                    .OrderBy(m => m.BoothAssignmentDeadline)
                    .ToList(),

                // 最近 5 筆待審核報名
                PendingApplications = pendingApplications,

                // 最近 3 場即將舉辦的市集
                UpcomingMarkets = marketDtos
                    .Where(m =>
                        m.ReviewStatus == 3 &&
                        m.StartDate.HasValue &&
                        m.StartDate.Value.Date >= today)
                    .OrderBy(m => m.StartDate)
                    .Take(3)
                    .ToList(),

                // 沿用既有刊登額度 Service
                ListingCredit = new OrganizerDashboardListingCreditDTO
                {
                    AvailableCredits =
                        _listingCreditService.GetAvailableCredits(organizerId),

                    NearestExpireDate =
                        _listingCreditService.GetNearestExpireDate(organizerId),

                    NearestExpireCredits =
                        _listingCreditService.GetNearestExpireCredits(organizerId)
                }
            };
        }
    }
}

