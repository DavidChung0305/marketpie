using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台「行事曆與公告」：攤商只能管理自己的行程與公告，網址不帶 vendorId，從 Session 認人
// 新增行程、發公告、臨時不出攤會通知追蹤品牌的會員
[Route("api/vendor")]
[ApiController]
[VendorAuthorize]
public class VendorCalendarController : ControllerBase
{
    private readonly VendorStallService _stallService;
    private readonly VendorCalendarService _calendarService;

    public VendorCalendarController(VendorStallService stallService, VendorCalendarService calendarService)
    {
        _stallService = stallService;
        _calendarService = calendarService;
    }

    // GET: api/vendor/calendar?from=2026-10-01&to=2026-10-31
    // 平台市集（報名通過且已付款）一天一筆＋自填行程；不給區間就是今天起一年內
    [HttpGet("calendar")]
    public async Task<ActionResult<List<CalendarItemDTO>>> GetCalendar([FromQuery] CalendarQueryDTO query)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        var range = VendorCalendarService.ResolveRange(query);
        if (range == null)
            return RangeInvalid();

        return await _calendarService.GetCalendarAsync(vendor.VendorId, range.Value.From, range.Value.To);
    }

    // POST: api/vendor/events
    [HttpPost("events")]
    public async Task<ActionResult<CalendarItemDTO>> PostEvent(VendorEventSaveDTO dto)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        CalendarResult result = await _calendarService.CreateEventAsync(vendor, dto);
        if (result.Kind != CalendarResult.ResultKind.Success)
            return ToErrorResponse(result);

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }

    // PUT: api/vendor/events/5
    [HttpPut("events/{id:int}")]
    public async Task<ActionResult<CalendarItemDTO>> PutEvent(int id, VendorEventSaveDTO dto)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        CalendarResult result = await _calendarService.UpdateEventAsync(vendor.VendorId, id, dto);
        if (result.Kind != CalendarResult.ResultKind.Success)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    // DELETE: api/vendor/events/5（已通知過追蹤者的未來行程，會再通知追蹤者行程取消）
    [HttpDelete("events/{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        CalendarResult result = await _calendarService.DeleteEventAsync(vendor, id);
        if (result.Kind != CalendarResult.ResultKind.Success)
            return ToErrorResponse(result);

        return NoContent();
    }

    // POST: api/vendor/calendar/cancel { source: "market" | "event", id, reason }
    // 宣布臨時不出攤；平台市集不改報名與付款資料
    [HttpPost("calendar/cancel")]
    public async Task<IActionResult> Cancel(CalendarCancelDTO dto)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        CalendarResult result = await _calendarService.CancelAsync(vendor, dto);
        if (result.Kind != CalendarResult.ResultKind.Success)
            return ToErrorResponse(result);

        return NoContent();
    }

    // GET: api/vendor/announcements?page=1&pageSize=10
    [HttpGet("announcements")]
    public async Task<ActionResult<VendorAnnouncementListDTO>> GetAnnouncements([FromQuery] PageQueryDTO query)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        return await _calendarService.GetAnnouncementsAsync(vendor.VendorId, query);
    }

    // POST: api/vendor/announcements
    [HttpPost("announcements")]
    public async Task<ActionResult<VendorAnnouncementDTO>> PostAnnouncement(VendorAnnouncementCreateDTO dto)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        VendorAnnouncementDTO created = await _calendarService.CreateAnnouncementAsync(vendor, dto);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    // DELETE: api/vendor/announcements/5（連同已送給追蹤者的通知一起刪除）
    [HttpDelete("announcements/{id:int}")]
    public async Task<IActionResult> DeleteAnnouncement(int id)
    {
        Vendor? vendor = await GetVendorAsync();
        if (vendor == null)
            return VendorNotFound();

        if (!await _calendarService.DeleteAnnouncementAsync(vendor.VendorId, id))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這則公告");

        return NoContent();
    }

    private ObjectResult ToErrorResponse(CalendarResult result)
    {
        if (result.Kind == CalendarResult.ResultKind.Invalid)
        {
            ModelState.AddModelError(result.Field!, result.Message);
            return ApiValidationResponse.Create(ModelState);
        }
        if (result.Kind == CalendarResult.ResultKind.NotFound)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Message);

        ProblemDetails problem = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = result.Message
        };
        problem.Extensions["code"] = result.Code;
        return Conflict(problem);
    }

    private BadRequestObjectResult RangeInvalid()
    {
        ModelState.AddModelError("to", $"結束日期不能早於開始日期，區間最多 {VendorCalendarService.MaxRangeDays} 天");
        return ApiValidationResponse.Create(ModelState);
    }

    private ObjectResult VendorNotFound()
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");
    }

    // VendorAuthorize 已確認 Session 有登入者
    private Task<Vendor?> GetVendorAsync()
    {
        int accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
        return _stallService.GetVendorByAccountIdAsync(accountId);
    }
}
