using prjMarketPie.Helpers;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 攤商行事曆與公告：平台市集（報名通過且已付款）＋攤商自填的平台外行程
    // 新增行程、發公告、臨時不出攤都會通知追蹤品牌的會員（見 NotificationService）
    public class VendorCalendarService
    {
        // 行事曆一次最多查 366 天
        public const int MaxRangeDays = 366;

        private readonly MarketpiedbContext _context;
        private readonly NotificationService _notificationService;

        public VendorCalendarService(MarketpiedbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // 查詢區間：不給就是今天起一年內；回傳 null 代表區間不合法
        public static (DateOnly From, DateOnly To)? ResolveRange(CalendarQueryDTO query)
        {
            DateOnly from = query.From == null ? DateOnly.FromDateTime(TaiwanTime.Today) : DateOnly.FromDateTime(query.From.Value);
            DateOnly to = query.To == null ? from.AddDays(MaxRangeDays - 1) : DateOnly.FromDateTime(query.To.Value);
            if (to < from || to.DayNumber - from.DayNumber >= MaxRangeDays)
                return null;
            return (from, to);
        }

        // ── 行事曆 ──────────────────────────────────────────

        public async Task<List<CalendarItemDTO>> GetCalendarAsync(int vendorId, DateOnly from, DateOnly to)
        {
            List<CalendarItemDTO> items = new List<CalendarItemDTO>();
            items.AddRange(await GetMarketItemsAsync(vendorId, from, to));

            List<VendorEvent> events = await _context.VendorEvents
                .AsNoTracking()
                .Where(e => e.VendorId == vendorId && e.EventDate >= from && e.EventDate <= to)
                .ToListAsync();
            items.AddRange(events.Select(ToItem));

            return items
                .OrderBy(i => i.Date)
                .ThenBy(i => i.StartTime ?? "")
                .ThenBy(i => i.Title)
                .ToList();
        }

        // 參加的平台市集：報名通過、已付款，市集審核通過且已上架或已結束（和品牌頁的出攤場次相同）
        private IQueryable<ParticipationRow> Participations(int vendorId)
        {
            return from a in _context.VendorApplications
                   join m in _context.Markets on a.MarketId equals m.MarketId
                   join p in _context.Payments on a.PaymentId equals p.PaymentId
                   where a.VendorId == vendorId
                         && a.ReviewStatus == 1
                         && p.PaymentStatus == 1
                         && m.ReviewStatus == 3
                         && (m.Status == 1 || m.Status == 3)
                         && m.StartDate != null
                         && m.EndDate != null
                   select new ParticipationRow
                   {
                       MarketId = m.MarketId,
                       Name = m.MarketName,
                       StartDate = m.StartDate!.Value,
                       EndDate = m.EndDate!.Value,
                       City = m.City,
                       District = m.District,
                       Address = m.Address,
                       Status = m.Status,
                       // 主辦方正式公布攤位安排前不顯示攤位編號
                       BoothNumber = m.BoothAssignmentPublishedAt != null ? a.BoothNumber : null
                   };
        }

        // 平台市集一天一筆：有每日時間（MarketSchedules）就用它，沒有就展開活動期間的每一天
        private async Task<List<CalendarItemDTO>> GetMarketItemsAsync(int vendorId, DateOnly from, DateOnly to)
        {
            DateTime fromTime = from.ToDateTime(TimeOnly.MinValue);
            DateTime toTime = to.ToDateTime(TimeOnly.MinValue);
            List<ParticipationRow> markets = await Participations(vendorId)
                .Where(m => m.StartDate <= toTime && m.EndDate >= fromTime)
                .ToListAsync();
            if (markets.Count == 0)
                return new List<CalendarItemDTO>();

            List<int> marketIds = markets.Select(m => m.MarketId).ToList();
            List<MarketSchedule> schedules = await _context.MarketSchedules
                .AsNoTracking()
                .Where(s => marketIds.Contains(s.MarketId))
                .ToListAsync();
            Dictionary<int, string> absences = await _context.VendorMarketAbsences
                .Where(a => a.VendorId == vendorId && marketIds.Contains(a.MarketId))
                .ToDictionaryAsync(a => a.MarketId, a => a.Reason);

            List<CalendarItemDTO> items = new List<CalendarItemDTO>();
            foreach (ParticipationRow m in markets)
            {
                absences.TryGetValue(m.MarketId, out string? reason);
                List<MarketSchedule> days = schedules.Where(s => s.MarketId == m.MarketId).ToList();
                if (days.Count == 0)
                {
                    // 沒有設定每日時間：活動期間每天一筆，不顯示時間
                    for (DateOnly d = DateOnly.FromDateTime(m.StartDate); d <= DateOnly.FromDateTime(m.EndDate); d = d.AddDays(1))
                        days.Add(new MarketSchedule { MarketId = m.MarketId, ScheduleDate = d });
                }

                foreach (MarketSchedule day in days.Where(s => s.ScheduleDate >= from && s.ScheduleDate <= to))
                {
                    bool hasTime = day.MarketScheduleId != 0;
                    items.Add(new CalendarItemDTO
                    {
                        Source = "market",
                        Id = m.MarketId,
                        Title = m.Name,
                        Date = day.ScheduleDate.ToDateTime(TimeOnly.MinValue),
                        StartTime = hasTime ? day.StartTime.ToString("HH:mm") : null,
                        EndTime = hasTime ? day.EndTime.ToString("HH:mm") : null,
                        City = m.City,
                        District = m.District,
                        Address = m.Address,
                        BoothNumber = m.BoothNumber,
                        IsCancelled = reason != null,
                        CancelReason = reason
                    });
                }
            }
            return items;
        }

        // ── 自填行程 ────────────────────────────────────────

        public async Task<CalendarResult> CreateEventAsync(Vendor vendor, VendorEventSaveDTO dto)
        {
            CalendarResult? invalid = ValidateEvent(dto);
            if (invalid != null)
                return invalid;

            VendorEvent entity = new VendorEvent { VendorId = vendor.VendorId, CreatedTime = TaiwanTime.Now };
            CopyEvent(dto, entity);
            _context.VendorEvents.Add(entity);

            List<int> recipients = await _notificationService.GetRecipientsAsync(vendor.VendorId);
            if (recipients.Count > 0)
            {
                entity.IsNotified = true;
                _notificationService.Add(recipients, NotificationService.TypeBrandEvent, vendor.VendorId, null,
                    $"{vendor.VendorName} 新增了出攤行程",
                    $"{FormatDay(entity.EventDate)} {FormatTime(entity.StartTime)}–{FormatTime(entity.EndTime)}・{FormatPlace(entity.City, entity.District, entity.Address)}｜{entity.Title}");
            }

            await _context.SaveChangesAsync();
            return CalendarResult.Success(ToItem(entity));
        }

        // 只改內容，不重發通知；已取消、已過去的行程不能改
        public async Task<CalendarResult> UpdateEventAsync(int vendorId, int eventId, VendorEventSaveDTO dto)
        {
            VendorEvent? entity = await _context.VendorEvents
                .FirstOrDefaultAsync(e => e.VendorEventId == eventId && e.VendorId == vendorId);
            if (entity == null)
                return CalendarResult.NotFound("找不到這個行程");
            if (entity.IsCancelled)
                return CalendarResult.Conflict("alreadyCancelled", "這個行程已經宣布不出攤，不能再修改");
            if (entity.EventDate < Today())
                return CalendarResult.Conflict("eventPast", "行程已經過去，不能再修改");

            CalendarResult? invalid = ValidateEvent(dto);
            if (invalid != null)
                return invalid;

            CopyEvent(dto, entity);
            entity.UpdatedTime = TaiwanTime.Now;
            await _context.SaveChangesAsync();
            return CalendarResult.Success(ToItem(entity));
        }

        // 已經通知過追蹤者、還沒過去的行程，刪除時另外通知追蹤者「行程取消」（原本的新行程通知保留）；
        // 已宣布不出攤（追蹤者已經知道）或已過去的行程直接刪除
        public async Task<CalendarResult> DeleteEventAsync(Vendor vendor, int eventId)
        {
            VendorEvent? entity = await _context.VendorEvents
                .FirstOrDefaultAsync(e => e.VendorEventId == eventId && e.VendorId == vendor.VendorId);
            if (entity == null)
                return CalendarResult.NotFound("找不到這個行程");

            if (entity.IsNotified && !entity.IsCancelled && entity.EventDate >= Today())
            {
                List<int> recipients = await _notificationService.GetRecipientsAsync(vendor.VendorId);
                _notificationService.Add(recipients, NotificationService.TypeBrandAbsence, vendor.VendorId, null,
                    $"{vendor.VendorName} 取消了出攤行程",
                    $"{FormatDay(entity.EventDate)} {FormatTime(entity.StartTime)}–{FormatTime(entity.EndTime)}・{FormatPlace(entity.City, entity.District, entity.Address)}｜{entity.Title}");
            }

            _context.VendorEvents.Remove(entity);
            await _context.SaveChangesAsync();
            return CalendarResult.Success();
        }

        private static CalendarResult? ValidateEvent(VendorEventSaveDTO dto)
        {
            if (dto.EventDate!.Value < Today())
                return CalendarResult.Invalid("eventDate", "日期不能早於今天");
            if (TimeOnly.Parse(dto.EndTime) <= TimeOnly.Parse(dto.StartTime))
                return CalendarResult.Invalid("endTime", "結束時間要晚於開始時間");
            return null;
        }

        private static void CopyEvent(VendorEventSaveDTO dto, VendorEvent entity)
        {
            entity.Title = dto.Title.Trim();
            entity.EventDate = dto.EventDate!.Value;
            entity.StartTime = TimeOnly.Parse(dto.StartTime);
            entity.EndTime = TimeOnly.Parse(dto.EndTime);
            entity.City = dto.City.Trim();
            entity.District = Blank(dto.District);
            entity.Address = Blank(dto.Address);
            entity.Note = Blank(dto.Note);
        }

        // ── 臨時不出攤 ──────────────────────────────────────

        public async Task<CalendarResult> CancelAsync(Vendor vendor, CalendarCancelDTO dto)
        {
            string reason = dto.Reason.Trim();
            return dto.Source == "market"
                ? await CancelMarketAsync(vendor, dto.Id, reason)
                : await CancelEventAsync(vendor, dto.Id, reason);
        }

        // 平台市集：不改報名與付款資料，只記錄不出攤；通知追蹤者與收藏這場市集的會員
        private async Task<CalendarResult> CancelMarketAsync(Vendor vendor, int marketId, string reason)
        {
            ParticipationRow? market = await Participations(vendor.VendorId)
                .FirstOrDefaultAsync(m => m.MarketId == marketId);
            if (market == null)
                return CalendarResult.Conflict("notParticipating", "只能對報名通過且已付款的市集宣布不出攤");
            if (market.Status != 1 || market.EndDate < TaiwanTime.Today)
                return CalendarResult.Conflict("eventPast", "市集已經結束");
            if (await _context.VendorMarketAbsences.AnyAsync(a => a.VendorId == vendor.VendorId && a.MarketId == marketId))
                return CalendarResult.Conflict("alreadyCancelled", "這場已經宣布不出攤");

            _context.VendorMarketAbsences.Add(new VendorMarketAbsence
            {
                VendorId = vendor.VendorId,
                MarketId = marketId,
                Reason = reason,
                CreatedTime = TaiwanTime.Now
            });

            List<int> recipients = await _notificationService.GetRecipientsAsync(vendor.VendorId, marketId);
            string range = FormatRange(DateOnly.FromDateTime(market.StartDate), DateOnly.FromDateTime(market.EndDate));
            _notificationService.Add(recipients, NotificationService.TypeBrandAbsence, vendor.VendorId, marketId,
                $"{vendor.VendorName} 臨時不出攤",
                $"{market.Name}（{range}）：{reason}");

            await _context.SaveChangesAsync();
            return CalendarResult.Success();
        }

        private async Task<CalendarResult> CancelEventAsync(Vendor vendor, int eventId, string reason)
        {
            VendorEvent? entity = await _context.VendorEvents
                .FirstOrDefaultAsync(e => e.VendorEventId == eventId && e.VendorId == vendor.VendorId);
            if (entity == null)
                return CalendarResult.NotFound("找不到這個行程");
            if (entity.IsCancelled)
                return CalendarResult.Conflict("alreadyCancelled", "這個行程已經宣布不出攤");
            if (entity.EventDate < Today())
                return CalendarResult.Conflict("eventPast", "行程已經過去");

            entity.IsCancelled = true;
            entity.CancelReason = reason;
            entity.CancelledTime = TaiwanTime.Now;

            List<int> recipients = await _notificationService.GetRecipientsAsync(vendor.VendorId);
            _notificationService.Add(recipients, NotificationService.TypeBrandAbsence, vendor.VendorId, null,
                $"{vendor.VendorName} 臨時不出攤",
                $"{FormatDay(entity.EventDate)} {entity.Title}：{reason}");

            await _context.SaveChangesAsync();
            return CalendarResult.Success();
        }

        // ── 公告 ────────────────────────────────────────────

        public async Task<VendorAnnouncementListDTO> GetAnnouncementsAsync(int vendorId, PageQueryDTO query)
        {
            IQueryable<VendorAnnouncement> all = _context.VendorAnnouncements.Where(a => a.VendorId == vendorId);
            return new VendorAnnouncementListDTO
            {
                Items = await all
                    .OrderByDescending(a => a.CreatedTime)
                    .ThenByDescending(a => a.VendorAnnouncementId)
                    .Skip((query.Page - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .Select(a => new VendorAnnouncementDTO
                    {
                        AnnouncementId = a.VendorAnnouncementId,
                        Title = a.Title,
                        Content = a.Content,
                        CreatedTime = a.CreatedTime
                    })
                    .ToListAsync(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = await all.CountAsync()
            };
        }

        public async Task<VendorAnnouncementDTO> CreateAnnouncementAsync(Vendor vendor, VendorAnnouncementCreateDTO dto)
        {
            VendorAnnouncement entity = new VendorAnnouncement
            {
                VendorId = vendor.VendorId,
                Title = dto.Title.Trim(),
                Content = dto.Content.Trim(),
                // 不帶時區，和從資料庫讀出來的格式一致（2026-10-15T11:19:55）
                CreatedTime = DateTime.SpecifyKind(TaiwanTime.Now, DateTimeKind.Unspecified)
            };
            _context.VendorAnnouncements.Add(entity);

            // 通知要記下公告 ID，所以先存公告取得 ID，再寫通知；同一個交易，任一步失敗都不留資料
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.SaveChangesAsync();

            List<int> recipients = await _notificationService.GetRecipientsAsync(vendor.VendorId);
            _notificationService.Add(recipients, NotificationService.TypeBrandAnnouncement, vendor.VendorId, null,
                $"{vendor.VendorName}：{entity.Title}", entity.Content, entity.VendorAnnouncementId);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return new VendorAnnouncementDTO
            {
                AnnouncementId = entity.VendorAnnouncementId,
                Title = entity.Title,
                Content = entity.Content,
                CreatedTime = entity.CreatedTime
            };
        }

        // 連同已送給追蹤者的通知（已讀、未讀）一起刪除；找不到或不是自己的公告回 false
        public async Task<bool> DeleteAnnouncementAsync(int vendorId, int announcementId)
        {
            bool exists = await _context.VendorAnnouncements
                .AnyAsync(a => a.VendorAnnouncementId == announcementId && a.VendorId == vendorId);
            if (!exists)
                return false;

            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.Notifications
                .Where(n => n.VendorAnnouncementId == announcementId)
                .ExecuteDeleteAsync();
            int deleted = await _context.VendorAnnouncements
                .Where(a => a.VendorAnnouncementId == announcementId && a.VendorId == vendorId)
                .ExecuteDeleteAsync();
            await transaction.CommitAsync();
            return deleted > 0;
        }

        // ── 共用 ────────────────────────────────────────────

        private static CalendarItemDTO ToItem(VendorEvent e)
        {
            return new CalendarItemDTO
            {
                Source = "event",
                Id = e.VendorEventId,
                Title = e.Title,
                Date = e.EventDate.ToDateTime(TimeOnly.MinValue),
                StartTime = FormatTime(e.StartTime),
                EndTime = FormatTime(e.EndTime),
                City = e.City,
                District = e.District,
                Address = e.Address,
                Note = e.Note,
                IsCancelled = e.IsCancelled,
                CancelReason = e.CancelReason
            };
        }

        private static DateOnly Today() => DateOnly.FromDateTime(TaiwanTime.Today);

        private static string? Blank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private static string FormatTime(TimeOnly time) => time.ToString("HH:mm");

        private static readonly CultureInfo ZhTw = new CultureInfo("zh-TW");

        // 10/18（六）
        private static string FormatDay(DateOnly date) => $"{date.Month}/{date.Day}（{ZhTw.DateTimeFormat.GetShortestDayName(date.DayOfWeek)}）";

        private static string FormatRange(DateOnly from, DateOnly to) =>
            from == to ? FormatDay(from) : $"{FormatDay(from)}–{FormatDay(to)}";

        private static string FormatPlace(string city, string? district, string? address) => city + district + address;

        private class ParticipationRow
        {
            public int MarketId { get; set; }
            public string Name { get; set; } = null!;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string? City { get; set; }
            public string? District { get; set; }
            public string? Address { get; set; }
            public int Status { get; set; }
            public string? BoothNumber { get; set; }
        }
    }
}
