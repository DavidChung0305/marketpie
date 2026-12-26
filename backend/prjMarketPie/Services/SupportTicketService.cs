using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prjMarketPie.Services
{
    public class SupportTicketService
    {
        private readonly MarketpiedbContext _context;

        public SupportTicketService(MarketpiedbContext context)
        {
            _context = context;
        }

        //取得指定使用者的所有案件
        public async Task<List<SupportTicketDTO>>GetMyTicketsAsync(int accountId)
        {
            var tickets = await _context.SupportTickets
                .AsNoTracking()
                .Where(t=>t.AccountId==accountId)
                .OrderByDescending(t=>t.CreatedTime)
                .ToListAsync();

            return tickets.Select(t=>new SupportTicketDTO
            {
                TicketId = t.TicketId,
                TicketNo = t.TicketNo,
                Subject = t.Subject,
                Description = t.Description,
                Status = t.Status,
                StatusName = GetStatusName(t.Status),
                StaffId = t.StaffId,
                Reply = t.Reply,
                CreatedTime = t.CreatedTime.ToString("yyyy-MM-dd HH: mm"),
                    UpdatedTime = t.UpdatedTime?.ToString("yyyy-MM-dd HH: mm"),
                CategoryId = t.CategoryId,
                CategoryName = GetCategoryName(t.CategoryId)
            } ).ToList();
        }

        //建立新案件
        public async Task<SupportTicketDTO>
            CreateTicketAsync(int accountId, SupportTicketCreateDTO dto)
        {
            var ticket = new SupportTicket
            {
                TicketNo = GenerateTicketNo(),
                AccountId = accountId,
                MarketId = dto.MarketId,
                Subject = dto.Subject.Trim(),
                Description = dto.Description.Trim(),
                Status = 0, // 0: 未處理
                CreatedTime = TaiwanTime.Now,
                CategoryId = dto.CategoryId
            };

            _context.SupportTickets.Add(ticket);
            await _context.SaveChangesAsync();

            return new SupportTicketDTO
            {
                TicketId = ticket.TicketId,
                TicketNo = ticket.TicketNo,
                Subject = ticket.Subject,
                Description = ticket.Description,
                Status = ticket.Status,
                StatusName = GetStatusName(ticket.Status),
                CreatedTime = ticket.CreatedTime.ToString("yyyy-MM-dd HH:mm"),
                CategoryId = ticket.CategoryId,
                CategoryName = GetCategoryName(ticket.CategoryId)
            };
        }

        //生成不可重複案件編號(不超過20個字元)
        private string GenerateTicketNo()
        {
            //格式:TK + yyyyMMddHHmmss + 3位隨機數，共 19 碼
            string timestamp = TaiwanTime.Now.ToString("yyyyMMddHHmmss");
            int randomPart = Random.Shared.Next(100, 999);
            return $"TK{timestamp}{randomPart}";
        }

        //狀態轉譯
        private string GetStatusName(int status) => status switch
        {
            0 => "待處理",
            1 => "處理中",
            2 => "已回覆",
            3 => "已結案",
            _ => "未知狀態"
        };

        // 類別代碼轉譯
        private static string GetCategoryName(int categoryId) => ((CEnums.TicketCategory)categoryId) switch
        {
            CEnums.TicketCategory.一般問題 => "一般問題",
            CEnums.TicketCategory.帳號問題 => "帳號問題",
            CEnums.TicketCategory.刊登問題 => "刊登問題",
            CEnums.TicketCategory.修改申請 => "修改申請",
            CEnums.TicketCategory.審核問題 => "審核問題",
            CEnums.TicketCategory.報名問題 => "報名問題",
            CEnums.TicketCategory.繳費問題 => "繳費問題",
            CEnums.TicketCategory.檢舉用戶 => "檢舉用戶",
            CEnums.TicketCategory.其他問題 => "其他問題",
            _ => "未知類別"
        };
    }
}
