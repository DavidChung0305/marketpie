
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [OrganizerAuthorize]
    [Route("api/organizer/dashboard")]
    [ApiController]
    public class OrganizerDashboardController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly OrganizerDashboardService _dashboardService;

        public OrganizerDashboardController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            OrganizerDashboardService dashboardService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _dashboardService = dashboardService;
        }

        // GET: api/organizer/dashboard
        [HttpGet]
        public async Task<ActionResult<OrganizerDashboardDTO>> GetDashboard()
        {
            // 1. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
            {
                return Unauthorized(new
                {
                    message = "請先登入"
                });
            }

            // 2. 確認目前帳號具有主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
            {
                return StatusCode(403, new
                {
                    message = "沒有主辦方權限"
                });
            }

            // 3. 呼叫 Dashboard Service
            OrganizerDashboardDTO dashboard =
                await _dashboardService.GetDashboardAsync(
                    organizer.OrganizerId);

            // 4. 回傳主辦方總覽資料
            return Ok(dashboard);
        }
    }
}
