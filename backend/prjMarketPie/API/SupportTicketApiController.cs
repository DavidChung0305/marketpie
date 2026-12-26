using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;
using System.Threading.Tasks;

namespace prjMarketPie.API
{
    [Route("api/support-tickets")]
    [ApiController]
    public class SupportTicketApiController : ControllerBase
    {
        private readonly SupportTicketService _ticketService;
        private readonly CCurrentPersonService _cpService;

        public SupportTicketApiController(SupportTicketService ticketService, CCurrentPersonService cpService)
        {
            _ticketService = ticketService;
            _cpService = cpService;
        }

        //GET:取得目前登入者的所有案件(api/support-tickets)
        [HttpGet]
        public async Task<IActionResult> GetMyTickets()
        {
            int? accountId = _cpService.GetAccountId(CEnums.LoginType.User);
            if (!accountId.HasValue)
            {
                return Unauthorized(new { message = "請先登入後再查看諮詢紀錄" });
            }
            var list = await _ticketService.GetMyTicketsAsync(accountId.Value);
            return Ok(list);
        }

        //POST:建立新案件單(api/support-tickets)
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] SupportTicketCreateDTO dto)
        {
            int? accountId = _cpService.GetAccountId(CEnums.LoginType.User);
            if(!accountId.HasValue)
            {
                return Unauthorized(new { message = "請先登入後再建立諮詢單" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _ticketService.CreateTicketAsync(accountId.Value,dto);
            return Ok(result);
        }
    }
}
