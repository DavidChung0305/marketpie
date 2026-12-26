using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 攤位費繳費期限（依 f2《招商審核付款攤位安排時程規格 v1.1》第四節）：
    // 審核通過當天算第 1 天，給 5 個日曆日，第 5 天（ReviewTime + 4 天）23:59:59 截止；
    // 但不晚於市集開始前 5 天 23:59:59、不早於審核當天 23:59:59
    // PaymentDeadlineBackgroundService 每小時跑一次：發付款提醒（通知 type 3），過了期限 30 分鐘還沒付款就標成逾期
    public class PaymentDeadlineService
    {
        // VendorApplications.ReviewStatus：0 待審核 1 已通過 2 未通過 3 逾期未繳費
        public const int ReviewStatusExpired = 3;

        // 審核當天之後再加幾天（審核當天算第 1 天，共 5 天）
        public const int PaymentDays = 4;

        // 最晚是市集開始前幾天
        public const int DaysBeforeMarket = 5;

        // 期限前剛進綠界付款頁的，付款結果可能晚一點才回來，背景工作多等 30 分鐘才標逾期
        public static readonly TimeSpan Grace = TimeSpan.FromMinutes(30);

        // 小鈴鐺標題的開頭，也用來判斷這筆報名發過哪幾種提醒
        private const string ApprovedTitle = "報名審核通過，請於期限內繳費：";
        private const string DueSoonTitle = "繳費期限剩不到 1 天：";
        private const string ExpiredTitle = "逾期未繳費，報名已失效：";

        private static readonly string[] WeekDays = { "日", "一", "二", "三", "四", "五", "六" };

        private readonly MarketpiedbContext _context;
        private readonly NotificationService _notificationService;

        public PaymentDeadlineService(MarketpiedbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // 審核時間或市集開始日不明時回 null（不設期限）
        public static DateTime? GetDeadline(DateTime? reviewTime, DateTime? marketStartDate)
        {
            if (reviewTime == null || marketStartDate == null)
                return null;

            DateTime deadline = EndOfDay(reviewTime.Value.Date.AddDays(PaymentDays));
            DateTime latest = EndOfDay(marketStartDate.Value.Date.AddDays(-DaysBeforeMarket));
            if (deadline > latest)
                deadline = latest;
            DateTime earliest = EndOfDay(reviewTime.Value.Date);
            return deadline < earliest ? earliest : deadline;
        }

        // 10/20（二）23:59
        public static string FormatDeadline(DateTime deadline)
        {
            return $"{deadline:M/d}（{WeekDays[(int)deadline.DayOfWeek]}）{deadline:HH:mm}";
        }

        private static DateTime EndOfDay(DateTime date)
        {
            return date.AddDays(1).AddSeconds(-1);
        }

        // 回傳這次逾期的報名數
        public async Task<int> RunAsync()
        {
            DateTime now = TaiwanTime.Now;
            DateTime today = now.Date;

            // 審核通過、還沒付款（沒有付款單，或付款單還是 0 未付款）；
            // 市集已下架（Status 2、4）或已結束的不處理，留在歷史紀錄
            var due = await (
                from a in _context.VendorApplications
                join m in _context.Markets on a.MarketId equals m.MarketId
                join v in _context.Vendors on a.VendorId equals v.VendorId
                join p in _context.Payments on a.PaymentId equals p.PaymentId into ps
                from p in ps.DefaultIfEmpty()
                where a.ReviewStatus == 1 && a.ReviewTime != null
                      && (p == null || p.PaymentStatus == 0)
                      && m.Status != 2 && m.Status != 4
                      && m.StartDate != null && m.EndDate >= today
                select new { Application = a, m.MarketId, m.MarketName, m.StartDate, v.AccountId }
            ).ToListAsync();
            if (due.Count == 0)
                return 0;

            // 這幾場市集已發過的付款提醒，用來避免重複發送
            List<int> marketIds = due.Select(d => d.MarketId).Distinct().ToList();
            var sent = await _context.Notifications
                .Where(n => n.NotificationType == NotificationService.TypePaymentReminder
                    && n.MarketId != null && marketIds.Contains(n.MarketId.Value))
                .Select(n => new { n.AccountId, n.MarketId, n.Title, n.CreatedTime })
                .ToListAsync();

            int expired = 0;
            bool changed = false;
            foreach (var item in due)
            {
                VendorApplication application = item.Application;
                DateTime deadline = GetDeadline(application.ReviewTime, item.StartDate)!.Value;
                // 同一位攤商逾期後可以重報同一場，所以只看這次審核之後發的
                bool Sent(string title, DateTime since) => sent.Any(n => n.AccountId == item.AccountId
                    && n.MarketId == item.MarketId
                    && n.Title.StartsWith(title)
                    && n.CreatedTime >= since);
                DateTime dueSoon = deadline.AddDays(-1);
                List<int> to = new List<int> { item.AccountId };

                if (now > deadline + Grace)
                {
                    application.ReviewStatus = ReviewStatusExpired;
                    application.UpdatedTime = now;
                    _notificationService.Add(to, NotificationService.TypePaymentReminder, null, item.MarketId,
                        ExpiredTitle + item.MarketName,
                        $"你報名的「{item.MarketName}」沒有在 {FormatDeadline(deadline)} 前完成繳費，報名已失效，攤位已釋出給其他攤商。"
                        + "如果還想參加，可以在報名期間內重新報名。");
                    expired++;
                    changed = true;
                }
                else if (!Sent(ApprovedTitle, application.ReviewTime!.Value))
                {
                    _notificationService.Add(to, NotificationService.TypePaymentReminder, null, item.MarketId,
                        ApprovedTitle + item.MarketName,
                        $"你報名的「{item.MarketName}」已審核通過，請於 {FormatDeadline(deadline)} 前完成攤位費繳費，逾期視同報名失敗。");
                    changed = true;
                }
                // 審核通過的提醒是在剩不到 1 天時才發的，裡面已經寫了期限，就不再另外提醒
                else if (now >= dueSoon && !Sent(DueSoonTitle, application.ReviewTime!.Value)
                    && !Sent(ApprovedTitle, dueSoon))
                {
                    _notificationService.Add(to, NotificationService.TypePaymentReminder, null, item.MarketId,
                        DueSoonTitle + item.MarketName,
                        $"你報名的「{item.MarketName}」繳費期限是 {FormatDeadline(deadline)}，逾期報名會失效，攤位會釋出給其他攤商。");
                    changed = true;
                }
            }

            if (changed)
                await _context.SaveChangesAsync();
            return expired;
        }
    }
}
