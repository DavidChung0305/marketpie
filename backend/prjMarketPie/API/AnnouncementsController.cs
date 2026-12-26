using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementsController : ControllerBase
    {
        private readonly SystemAnnouncementService _service;

        public AnnouncementsController(SystemAnnouncementService service)
        {
            _service = service;
        }

        // GET: api/announcements/active
        [HttpGet("active")]
        public async Task<ActionResult<List<FrontAnnouncementDTO>>> GetActive()
        {
            var list = await _service.GetActiveAnnouncementsAsync();
            return Ok(list);
        }
    }
}