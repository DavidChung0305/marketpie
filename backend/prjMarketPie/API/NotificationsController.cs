using Microsoft.AspNetCore.Mvc;
using prjMarketPie.API.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台 Header 小鈴鐺：一般會員與攤商讀自己的通知（品牌新行程、公告、臨時不出攤、收藏市集的活動提醒）
// 網址不帶 accountId，從 Session 認人
[Route("api/notifications")]
[ApiController]
[FrontUserAuthorize]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET: api/notifications?page=1&pageSize=10
    // 已送出的通知，新的在前；unreadCount 是全部未讀數，給紅點用
    [HttpGet]
    public async Task<ActionResult<NotificationListDTO>> GetNotifications([FromQuery] PageQueryDTO query)
    {
        return await _notificationService.GetListAsync(GetAccountId(), query);
    }

    // POST: api/notifications/5/read
    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        if (!await _notificationService.MarkAsReadAsync(GetAccountId(), id))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這則通知");

        return NoContent();
    }

    // POST: api/notifications/read-all
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notificationService.MarkAllAsReadAsync(GetAccountId());
        return NoContent();
    }

    // MemberOrVendorAuthorize 已確認 Session 有登入者
    private int GetAccountId()
    {
        return HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
    }
}
