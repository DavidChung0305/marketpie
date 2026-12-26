using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 收藏市集的活動提醒：市集開始前 4 天內，發一則通知給收藏的一般會員與攤商，每人每場只發一次
    // MarketReminderBackgroundService 每小時跑一次；在 4 天內才收藏的，收藏當下由 FavoriteService 補發
    public class MarketReminderService
    {
        public const int DaysBefore = 4;

        private static readonly string[] WeekDays = { "日", "一", "二", "三", "四", "五", "六" };

        private readonly MarketpiedbContext _context;
        private readonly NotificationService _notificationService;

        public MarketReminderService(MarketpiedbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // 回傳這次發出的通知數；marketId、accountId 有值時只處理那場市集、那個人
        public async Task<int> SendDueRemindersAsync(int? marketId = null, int? accountId = null)
        {
            DateTime today = TaiwanTime.Today;
            DateTime until = today.AddDays(DaysBefore + 1);

            // 和公開列表相同：已上架、審核通過；今天到第 4 天之間開始
            var markets = await _context.Markets
                .Where(m => m.Status == 1 && m.ReviewStatus == 3
                    && m.StartDate >= today && m.StartDate < until
                    && (marketId == null || m.MarketId == marketId))
                .Select(m => new { m.MarketId, m.MarketName, StartDate = m.StartDate!.Value, m.City, m.District, m.Address })
                .ToListAsync();

            int count = 0;
            foreach (var market in markets)
            {
                IQueryable<int> memberAccounts =
                    from f in _context.MemberMarketFavorites
                    join m in _context.Members on f.MemberId equals m.MemberId
                    where f.MarketId == market.MarketId
                    select m.AccountId;
                IQueryable<int> vendorAccounts =
                    from f in _context.VendorMarketFavorites
                    join v in _context.Vendors on f.VendorId equals v.VendorId
                    where f.MarketId == market.MarketId
                    select v.AccountId;
                IQueryable<int> reminded = _context.Notifications
                    .Where(n => n.MarketId == market.MarketId && n.NotificationType == NotificationService.TypeMarketReminder)
                    .Select(n => n.AccountId);

                List<int> recipients = await memberAccounts.Union(vendorAccounts)
                    .Where(a => (accountId == null || a == accountId) && !reminded.Contains(a))
                    .ToListAsync();
                if (recipients.Count == 0)
                    continue;

                string place = $"{market.City}{market.District}{market.Address}";
                string content = $"你收藏的「{market.MarketName}」{When(market.StartDate, today)}開始"
                    + (place == "" ? "。" : $"，地點在{place}。");
                _notificationService.Add(recipients, NotificationService.TypeMarketReminder, null, market.MarketId,
                    $"收藏的市集即將開始：{market.MarketName}", content);
                count += recipients.Count;
            }

            if (count > 0)
                await _context.SaveChangesAsync();
            return count;
        }

        // 今天／明天／10/18（六）
        private static string When(DateTime startDate, DateTime today)
        {
            int days = (startDate.Date - today).Days;
            if (days == 0)
                return "今天";
            if (days == 1)
                return $"明天（{startDate:M/d}）";
            return $"在 {startDate:M/d}（{WeekDays[(int)startDate.DayOfWeek]}）";
        }
    }
}
