using Microsoft.AspNetCore.Mvc;
using prjMarketPie.API.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台「特色品牌」：公開頁面，不用登入；追蹤品牌限一般會員
// stallId 就是 Vendors.VendorID
[Route("api/brands")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly BrandService _brandService;
    private readonly VendorCalendarService _calendarService;

    public BrandsController(BrandService brandService, VendorCalendarService calendarService)
    {
        _brandService = brandService;
        _calendarService = calendarService;
    }

    // GET: api/brands?keyword=&categoryGroup=&sort=upcoming&page=1&pageSize=12
    [HttpGet]
    public async Task<ActionResult<BrandListDTO>> GetBrands([FromQuery] BrandQueryDTO query)
    {
        return await _brandService.GetBrandsAsync(query);
    }

    // GET: api/brands/following（我追蹤的品牌，最近追蹤的在前；品牌資料變不完整就不列出）
    [HttpGet("following")]
    [MemberAuthorize]
    public async Task<ActionResult<List<BrandListItemDTO>>> GetFollowing()
    {
        int? memberId = await GetMemberIdAsync();
        if (memberId == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到會員資料");

        return await _brandService.GetFollowedBrandsAsync(memberId.Value);
    }

    // GET: api/brands/5
    // 找不到或攤位資料不完整（未公開）都回 404；一般會員登入時 isFollowing 表示是否已追蹤
    [HttpGet("{stallId:int}")]
    public async Task<ActionResult<BrandDetailDTO>> GetBrand(int stallId)
    {
        int? memberId = null;
        int? accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID);
        if (accountId != null && HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID) == (int)CEnums.Role.一般會員)
            memberId = await _brandService.GetMemberIdAsync(accountId.Value);

        BrandDetailDTO? brand = await _brandService.GetBrandAsync(stallId, memberId);
        if (brand == null)
            return BrandNotFound();

        return brand;
    }

    // GET: api/brands/5/calendar?from=2026-10-01&to=2026-10-31
    // 平台市集與攤商自填行程；臨時不出攤的也列出（isCancelled），不給區間就是今天起一年內
    [HttpGet("{stallId:int}/calendar")]
    public async Task<ActionResult<List<CalendarItemDTO>>> GetCalendar(int stallId, [FromQuery] CalendarQueryDTO query)
    {
        if (!await _brandService.IsPublicAsync(stallId))
            return BrandNotFound();

        var range = VendorCalendarService.ResolveRange(query);
        if (range == null)
        {
            ModelState.AddModelError("to", $"結束日期不能早於開始日期，區間最多 {VendorCalendarService.MaxRangeDays} 天");
            return ApiValidationResponse.Create(ModelState);
        }

        return await _calendarService.GetCalendarAsync(stallId, range.Value.From, range.Value.To);
    }

    // GET: api/brands/5/announcements?page=1&pageSize=5
    [HttpGet("{stallId:int}/announcements")]
    public async Task<ActionResult<VendorAnnouncementListDTO>> GetAnnouncements(int stallId, [FromQuery] PageQueryDTO query)
    {
        if (!await _brandService.IsPublicAsync(stallId))
            return BrandNotFound();

        return await _calendarService.GetAnnouncementsAsync(stallId, query);
    }

    // PUT: api/brands/5/follow（重複追蹤不會出錯）
    [HttpPut("{stallId:int}/follow")]
    [MemberAuthorize]
    public async Task<ActionResult<BrandFollowDTO>> Follow(int stallId)
    {
        int? memberId = await GetMemberIdAsync();
        if (memberId == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到會員資料");

        BrandFollowDTO? result = await _brandService.FollowAsync(memberId.Value, stallId);
        if (result == null)
            return BrandNotFound();

        return result;
    }

    // DELETE: api/brands/5/follow
    [HttpDelete("{stallId:int}/follow")]
    [MemberAuthorize]
    public async Task<ActionResult<BrandFollowDTO>> Unfollow(int stallId)
    {
        int? memberId = await GetMemberIdAsync();
        if (memberId == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到會員資料");

        return await _brandService.UnfollowAsync(memberId.Value, stallId);
    }

    private ObjectResult BrandNotFound()
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這個品牌");
    }

    // MemberAuthorize 已確認 Session 有登入者
    private Task<int?> GetMemberIdAsync()
    {
        int accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
        return _brandService.GetMemberIdAsync(accountId);
    }
}
