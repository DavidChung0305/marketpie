using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Api
{
    [ApiController]
    [Route("api/listing/plans")]
    public class ListingPlanApiController : ControllerBase
    {
        private readonly MarketpiedbContext _context;

        public ListingPlanApiController(MarketpiedbContext context)
        {
            _context = context;
        }

        // GET: api/listing/plans
        // 公開取得目前可購買的刊登方案
        //重新push
        [HttpGet]
        public async Task<ActionResult<List<OrganizerListingPlanDTO>>> GetPlans()
        {
            var plans = await _context.ListingPlans
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Price)
                .Select(p => new OrganizerListingPlanDTO
                {
                    ListingPlanId = p.ListingPlanId,
                    PlanName = p.PlanName,
                    Price = p.Price,
                    ListingQuota = p.ListingQuota,
                    ValidMonths = p.ValidMonths,
                    Description = p.Description
                })
                .ToListAsync();

            return Ok(plans);
        }
    }
}