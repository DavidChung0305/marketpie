using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;
namespace prjMarketPie.API
{
    [ApiController]
    [Route("api/organizer/listing")]
    public class OrganizerListingApiController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly ListingCreditService _listingCreditService;

        public OrganizerListingApiController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            ListingCreditService listingCreditService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _listingCreditService = listingCreditService;
        }

        // GET: api/organizer/listing/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            // 1. 確認登入
            int? accountId =
                _currentPersonService.GetAccountId(CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null || organizer.RoleId != 5)
                return StatusCode(403, "沒有主辦方權限");

            // 3. 取得刊登額度摘要
            var dto = new ListingCreditSummaryDTO
            {
                AvailableCredits =
                    _listingCreditService.GetAvailableCredits(
                        organizer.OrganizerId),

                NearestExpireDate =
                    _listingCreditService.GetNearestExpireDate(
                        organizer.OrganizerId),

                NearestExpireCredits =
                    _listingCreditService.GetNearestExpireCredits(
                        organizer.OrganizerId)
            };

            // 4. 回傳資料
            return Ok(dto);
        }


       


    }
}
