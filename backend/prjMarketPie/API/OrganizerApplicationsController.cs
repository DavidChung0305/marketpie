
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [OrganizerAuthorize]
    [Route("api/organizer/applications")]
    [ApiController]
    public class OrganizerApplicationsController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly OrganizerApplicationService _applicationService;

        public OrganizerApplicationsController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            OrganizerApplicationService applicationService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _applicationService = applicationService;
        }

        // GET: api/organizer/applications
        // GET: api/organizer/applications?marketId=3
        [HttpGet]
        public async Task<IActionResult> GetApplications(
            [FromQuery] int? marketId)
        {
            // 1. 取得登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 查詢目前主辦方
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 3. 驗證查詢參數
            if (marketId.HasValue && marketId.Value <= 0)
                return BadRequest("市集 ID 必須大於 0");

            // 4. 查詢報名資料
            List<OrganizerApplicationListDTO> applications =
                await _applicationService.GetApplicationsAsync(
                    organizer.OrganizerId,
                    marketId);

            return Ok(applications);
        }

        // GET: api/organizer/applications/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetApplicationById(int id)
        {
            // 1. 驗證報名 ID
            if (id <= 0)
                return BadRequest("報名 ID 必須大於 0");

            // 2. 取得目前登入的帳號 ID
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 3. 查詢目前主辦方
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 4. 查詢報名詳情
            OrganizerApplicationDetailDTO? application =
                await _applicationService.GetApplicationByIdAsync(
                    organizer.OrganizerId,
                    id);

            // 5. 找不到報名或不屬於此主辦方
            if (application == null)
                return NotFound(new
                {
                    message = "找不到此報名資料"
                });

            return Ok(application);
        }



        // PATCH: api/organizer/applications/5/read
        [HttpPatch("{id:int}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            // 1. 驗證報名 ID
            if (id <= 0)
                return BadRequest("報名 ID 必須大於 0");

            // 2. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 3. 查詢目前主辦方
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 4. 更新已讀狀態
            bool success = await _applicationService.MarkAsReadAsync(
                organizer.OrganizerId,
                id);

            if (!success)
                return NotFound(new
                {
                    message = "找不到此報名資料"
                });

            // 5. 回傳結果
            return Ok(new
            {
                id,
                isRead = true,
                message = "已標記為已讀"
            });
        }



        // PUT: api/organizer/applications/5/review
        [HttpPut("{id:int}/review")]
        public async Task<IActionResult> ReviewApplication(
            int id,
            [FromBody] OrganizerApplicationReviewDTO dto)
        {
            // 1. 驗證報名 ID
            if (id <= 0)
                return BadRequest("報名 ID 必須大於 0");

            // 2. 驗證 DTO
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // 3. 取得目前登入帳號
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 4. 查詢目前主辦方
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value &&
                    o.RoleId == (int)CEnums.Role.主辦方);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 5. 執行審核
            OrganizerApplicationReviewResult result =
                await _applicationService.ReviewApplicationAsync(
                    organizer.OrganizerId,
                    id,
                    dto);

            // 6. 根據結果回傳 HTTP 狀態碼
            return result switch
            {
                OrganizerApplicationReviewResult.Success =>
                    Ok(new
                    {
                        id,
                        reviewStatus = dto.ReviewStatus,
                        message = "審核完成"
                    }),

                OrganizerApplicationReviewResult.NotFound =>
                    NotFound(new
                    {
                        message = "找不到此報名資料"
                    }),

                OrganizerApplicationReviewResult.AlreadyReviewed =>
                    Conflict(new
                    {
                        message = "此報名已完成審核，不可重複審核"
                    }),

                OrganizerApplicationReviewResult.BoothLimitReached =>
                    Conflict(new
                    {
                        message = "市集攤位名額已滿或尚未設定名額"
                    }),

                OrganizerApplicationReviewResult.InvalidReviewNote =>
                    BadRequest(new
                    {
                        message = "審核資料不正確，未通過時須填寫備註，且不可超過 200 字"
                    }),

                _ => StatusCode(500, new
                {
                    message = "審核失敗"
                })
            };
        }



    }
}
