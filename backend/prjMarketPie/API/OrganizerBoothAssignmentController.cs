using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [OrganizerAuthorize]
    [Route("api/organizer/markets/{marketId:int}/booth-assignments")]
    [ApiController]
    public class OrganizerBoothAssignmentController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly OrganizerBoothAssignmentService _boothAssignmentService;

        public OrganizerBoothAssignmentController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            OrganizerBoothAssignmentService boothAssignmentService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _boothAssignmentService = boothAssignmentService;
        }

        // GET: api/organizer/markets/5/booth-assignments
        [HttpGet]
        public async Task<IActionResult> GetBoothAssignments(int marketId)
        {
            // 1. 驗證市集 ID
            if (marketId <= 0)
                return BadRequest(new
                {
                    message = "市集 ID 必須大於 0"
                });

            // 2. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized(new
                {
                    message = "請先登入"
                });

            // 3. 查詢目前主辦方
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, new
                {
                    message = "沒有主辦方權限"
                });

            // 4. 取得攤位安排資料
            OrganizerBoothAssignmentDTO? result =
                await _boothAssignmentService.GetAssignmentAsync(
                    marketId,
                    organizer.OrganizerId);

            // 5. 市集不存在，或不屬於目前主辦方
            if (result == null)
                return NotFound(new
                {
                    message = "找不到此市集資料"
                });

            // 6. 回傳結果
            return Ok(result);
        }


        // PUT: api/organizer/markets/{marketId}/booth-assignments
        [HttpPut]
        public async Task<IActionResult> SaveBoothAssignments(
            int marketId,
            [FromBody] SaveBoothAssignmentsDTO dto)
        {
            // 1. 驗證市集 ID
            if (marketId <= 0)
            {
                return BadRequest(new
                {
                    message = "市集 ID 必須大於 0"
                });
            }

            // 2. 取得目前登入的帳號
            int? accountId = _currentPersonService
                .GetAccountId(CEnums.LoginType.User);

            if (accountId == null)
            {
                return Unauthorized(new
                {
                    message = "請先登入"
                });
            }

            // 3. 確認目前帳號具有主辦方身分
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

            // 4. 呼叫 Service 儲存攤位安排
            var result = await _boothAssignmentService.SaveAssignmentsAsync(
                marketId,
                organizer.OrganizerId,
                dto
            );

            // 5. 儲存失敗
            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            // 6. 儲存成功
            return Ok(new
            {
                message = result.Message
            });
        }


        // POST: api/organizer/markets/37/booth-assignments/start
        [HttpPost("start")]
        public async Task<IActionResult> StartBoothAssignment(int marketId)
        {
            // 1. 驗證市集 ID
            if (marketId <= 0)
                return BadRequest(new { message = "市集 ID 必須大於 0" });

            // 2. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized(new { message = "請先登入" });

            // 3. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, new { message = "沒有主辦方權限" });

            // 4. 呼叫 Service 執行業務邏輯
            var result = await _boothAssignmentService.StartAssignmentAsync(
                marketId,
                organizer.OrganizerId);

            // 5. 回傳結果
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        // POST: api/organizer/markets/37/booth-assignments/publish
        [HttpPost("publish")]
        public async Task<IActionResult> PublishBoothAssignment(int marketId)
        {
            // 1. 驗證市集 ID
            if (marketId <= 0)
                return BadRequest(new { message = "市集 ID 必須大於 0" });

            // 2. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized(new { message = "請先登入" });

            // 3. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, new { message = "沒有主辦方權限" });

            // 4. 呼叫 Service 正式公布攤位安排
            var result = await _boothAssignmentService.PublishAssignmentAsync(
                marketId,
                organizer.OrganizerId);

            // 5. 回傳結果
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }


    }
}