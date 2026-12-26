using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 前台通知（Header 小鈴鐺）：讀寫 Notifications
    // 品牌通知在攤商發布時就替每位收件人寫一筆（SendTime 是當下）；收藏市集的活動提醒由 MarketReminderService 定時寫入
    public class NotificationService
    {
        // Notifications.NotificationType；1～3 是既有的種子資料（市集審核、報名審核、付款提醒），付款提醒由 PaymentDeadlineService 寫入
        public const int TypeMarketReviewed = 1;      // 市集審核結果通知（給主辦方）
        public const int TypeApplicationRejected = 2;// 報名審核未通過
        public const int TypePaymentReminder = 3;// 報名審核通過
        public const int TypeMarketReminder = 4;
        public const int TypeBrandEvent = 5;
        public const int TypeBrandAnnouncement = 6;
        public const int TypeBrandAbsence = 7;
        public const int TypeNewApplication = 8;       // 攤商新報名需要審核通知（給主辦方）

        private readonly MarketpiedbContext _context;

        public NotificationService(MarketpiedbContext context)
        {
            _context = context;
        }

        // 品牌通知的收件人（AccountID，不重複）：追蹤這個品牌的會員；
        // 有 marketId 時再加上收藏這場市集的會員（收藏的攤商不通知）
        public async Task<List<int>> GetRecipientsAsync(int vendorId, int? marketId = null)
        {
            IQueryable<int> memberIds = _context.MemberBrandFollows
                .Where(f => f.VendorId == vendorId)
                .Select(f => f.MemberId);
            if (marketId != null)
            {
                memberIds = memberIds.Union(_context.MemberMarketFavorites
                    .Where(f => f.MarketId == marketId)
                    .Select(f => f.MemberId));
            }

            return await _context.Members
                .Where(m => memberIds.Contains(m.MemberId))
                .Select(m => m.AccountId)
                .Distinct()
                .ToListAsync();
        }

        // 加入待寫入的通知，由呼叫端和其他資料一起 SaveChanges（同一個交易）；不是品牌通知時 vendorId 給 null
        // 品牌公告通知帶 announcementId，刪除公告時才找得到要收回的通知
        public void Add(List<int> accountIds, int type, int? vendorId, int? marketId, string title, string content,
            int? announcementId = null)
        {
            DateTime now = TaiwanTime.Now;
            foreach (int accountId in accountIds)
            {
                _context.Notifications.Add(new Notification
                {
                    AccountId = accountId,
                    VendorId = vendorId,
                    MarketId = marketId,
                    VendorAnnouncementId = announcementId,
                    NotificationType = type,
                    Title = Truncate(title, 100),
                    Content = Truncate(content, 500),
                    IsRead = false,
                    SendTime = now,
                    CreatedTime = now
                });
            }
        }

        // 已送出的通知（SendTime 不是 null，且不晚於現在），新的在前
        private IQueryable<Notification> SentTo(int accountId)
        {
            DateTime now = TaiwanTime.Now;
            return _context.Notifications.Where(n =>
                n.AccountId == accountId && n.SendTime != null && n.SendTime <= now);
        }

        public async Task<NotificationListDTO> GetListAsync(int accountId, PageQueryDTO query)
        {
            IQueryable<Notification> sent = SentTo(accountId);

            List<NotificationDTO> items = await (
                from n in sent
                join v in _context.Vendors on n.VendorId equals v.VendorId into vj
                from v in vj.DefaultIfEmpty()
                orderby n.SendTime descending, n.NotificationId descending
                select new NotificationDTO
                {
                    NotificationId = n.NotificationId,
                    Type = n.NotificationType,
                    Title = n.Title,
                    Content = n.Content,
                    IsRead = n.IsRead,
                    SendTime = n.SendTime!.Value,
                    MarketId = n.MarketId,
                    VendorId = n.VendorId,
                    Brand = v == null ? null : v.VendorName,
                    Logo = v == null ? null : v.LogoImage
                })
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            // 若為攤商帳號，針對報名相關通知 (Type 2 或 3) 查出對應的 VendorApplicationId
            int? currentVendorId = await _context.Vendors
                .Where(v => v.AccountId == accountId)
                .Select(v => (int?)v.VendorId)
                .FirstOrDefaultAsync();

            if(currentVendorId!=null)
            {
                List<int> marketIds = items
                    .Where(i => i.MarketId != null && (i.Type == TypeApplicationRejected || i.Type == TypePaymentReminder))
                    .Select(i => i.MarketId!.Value)
                    .Distinct()
                    .ToList();

                if (marketIds.Count > 0) 
                {
                    var appMap = await _context.VendorApplications
                        .Where(a => a.VendorId == currentVendorId.Value && marketIds.Contains(a.MarketId))
                        .GroupBy(a => a.MarketId)
                        .Select(g => new
                        {
                            MarketId = g.Key,
                            ApplicationId = g.Max(a => a.VendorApplicationId)
                        })
                        .ToDictionaryAsync(x => x.MarketId, x => x.ApplicationId);

                    foreach(var item in items)
                    {
                        if(item.MarketId!=null&&appMap.TryGetValue(item.MarketId.Value,out int appId))
                        {
                            item.ApplicationId = appId;
                        }
                    }
                }
            }

            //針對攤商新報名通知 (Type 8) 查出對應的 VendorApplicationId，讓主辦方直達審核頁
            List<NotificationDTO>newAppItems=items
                .Where(i=>i.Type==TypeNewApplication&&i.MarketId!=null&&i.VendorId!=null)
                .ToList();

            if (newAppItems.Count > 0) 
            {
                List<int> marketIds = newAppItems.Select(i => i.MarketId!.Value).Distinct().ToList();
                List<int> vendorIds = newAppItems.Select(i => i.VendorId!.Value).Distinct().ToList();

                var appList = await _context.VendorApplications
                    .Where(a => marketIds.Contains(a.MarketId) && vendorIds.Contains(a.VendorId))
                        .Select(a => new
                        {
                            a.MarketId,
                            a.VendorId,
                            a.VendorApplicationId
                        })
                        .ToListAsync();

                foreach (var item in newAppItems)
                {
                    var matched = appList
                        .Where(a=>a.MarketId==item.MarketId&&a.VendorId==item.VendorId)
                        .OrderByDescending(a=>a.VendorApplicationId)
                        .FirstOrDefault();
                    if (matched != null)
                    {
                        item.ApplicationId = matched.VendorApplicationId;
                    }
                }
            }

            return new NotificationListDTO
            {
                Items = items,
                UnreadCount = await sent.CountAsync(n => !n.IsRead),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = await sent.CountAsync()
            };
        }

        // 找不到或不是自己的回 false
        public async Task<bool> MarkAsReadAsync(int accountId, int notificationId)
        {
            Notification? notification = await SentTo(accountId)
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId);
            if (notification == null)
                return false;

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task MarkAllAsReadAsync(int accountId)
        {
            await SentTo(accountId)
                .Where(n => !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }

        private static string Truncate(string text, int max)
        {
            return text.Length > max ? text.Substring(0, max - 1) + "…" : text;
        }
    }
}
