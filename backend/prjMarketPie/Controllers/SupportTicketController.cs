using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Controllers
{
    public class SupportTicketController : SuperController
    {
        private readonly MarketpiedbContext _context;

        public SupportTicketController(MarketpiedbContext context)
        {
            _context = context;
        }

        //客服案件列表
        [HttpGet]
        [Permission("A0010R")]
        public async Task<IActionResult> Index()
        {
            var tickets = await _context.SupportTickets
                .OrderByDescending(t => t.CreatedTime)
                .ToListAsync();

            List<CSupportTicketWrap> list = new List<CSupportTicketWrap>();
            foreach (var item in tickets)
            {
                list.Add(new CSupportTicketWrap { ticket = item });
            }

            return View(list);
        }

        //顯示回覆/處理頁面 (GET)
        [HttpGet]
        [Permission("A0010U")]
        public async Task<IActionResult> Reply(int id)
        {
            var ticket = await _context.SupportTickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == ticket.AccountId);
            string accountName = "未知會員";
            if (account != null)
            {
                var organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.AccountId == account.AccountId);

                if (organizer != null)
                {
                    accountName = organizer.OrganizerName;
                }
                else
                {
                    var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == account.AccountId);
                    if (vendor != null)
                    {
                        accountName = vendor.VendorName;
                    }
                    else
                    {
                        accountName = account.AccountEmail;
                    }
                }
            }

            var vm = new SupportTicketReplyViewModel
            {
                TicketId = ticket.TicketId,
                TicketNo = ticket.TicketNo,
                AccountId = ticket.AccountId,
                AccountName = accountName,
                AccountEmail = account != null ? account.AccountEmail : "未知會員",
                Subject = ticket.Subject,
                Description = ticket.Description,
                CreatedTime = ticket.CreatedTime,
                Reply = ticket.Reply ?? "",
                Status = ticket.Status == 0 ? 1 : ticket.Status ,// 預設帶入處理中(1)
                CategoryName = new CSupportTicketWrap { ticket= ticket }.CategoryName
            };

            return View(vm);
        }

        // 儲存客服回覆 (POST)
        [HttpPost]
        [Permission("A0010U")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, SupportTicketReplyViewModel vm)
        {
            if (id != vm.TicketId) return BadRequest();

            if (ModelState.IsValid)
            {
                var ticket = await _context.SupportTickets.FindAsync(id);
                if (ticket == null) return NotFound();

                // 更新欄位
                ticket.Reply = vm.Reply;
                ticket.Status = vm.Status;
                ticket.UpdatedTime = TaiwanTime.Now;

                //504g6vu,3n3登入客服 ID，未來可換成 Session/Claims (如: Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                ticket.StaffId = 1;

                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.SupportTickets.Any(e => e.TicketId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(vm);
        }
    }
}