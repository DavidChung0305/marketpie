using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Models;
using prjMarketPie.DTO;
using Microsoft.EntityFrameworkCore;

namespace prjMarketPie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryApiController : ControllerBase
    {
        private readonly MarketpiedbContext _context;

        public CategoryApiController(MarketpiedbContext context)
        {
            _context = context;
        }

        // Get: ApiAccount/GetCurrentUser
        [HttpGet("GetCategories")]
        public async Task<ActionResult<IEnumerable<CategoryOptionDTO>>> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive == true)
                .Select(c => new CategoryOptionDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryGroup = c.CategoryGroup
                })
                .ToListAsync();

            return Ok(categories);
        }

    }
}
