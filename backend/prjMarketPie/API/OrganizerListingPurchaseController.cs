
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [OrganizerAuthorize]
    [Route("api/organizer/listing-purchases")]
    [ApiController]
    public class OrganizerListingPurchaseController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly OrganizerListingPurchaseService _purchaseService;

        public OrganizerListingPurchaseController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            OrganizerListingPurchaseService purchaseService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _purchaseService = purchaseService;
        }

        // GET: api/organizer/listing-purchases
        [HttpGet]
        public async Task<ActionResult<List<OrganizerListingPurchaseDTO>>>
            GetPurchases()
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

            // 3. 呼叫 Service 取得購買紀錄
            List<OrganizerListingPurchaseDTO> purchases =
                await _purchaseService.GetPurchasesAsync(
                    organizer.OrganizerId);

            // 4. 回傳購買紀錄
            return Ok(purchases);
        }
    }
}
