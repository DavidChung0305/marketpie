using Microsoft.AspNetCore.Mvc;
using prjMarketPie.API.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 收藏市集：一般會員與攤商各自收藏，網址不帶 memberId／vendorId，從 Session 認人
// 開始前 4 天會收到「收藏的市集即將開始」通知（MarketReminderService）
[Route("api/favorites/markets")]
[ApiController]
[MemberOrVendorAuthorize]
public class FavoritesController : ControllerBase
{
    private readonly FavoriteService _favoriteService;

    public FavoritesController(FavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    // GET: api/favorites/markets/ids
    // 已收藏的市集 ID，前台用來顯示愛心
    [HttpGet("ids")]
    public async Task<ActionResult<List<int>>> GetIds()
    {
        FavoriteService.Owner? owner = await GetOwnerAsync();
        if (owner == null)
            return OwnerNotFound();

        return await _favoriteService.GetIdsAsync(owner);
    }

    // GET: api/favorites/markets
    // 收藏頁：含已結束、已下架的市集（看 state）
    [HttpGet]
    public async Task<ActionResult<List<FavoriteMarketDTO>>> GetFavorites()
    {
        FavoriteService.Owner? owner = await GetOwnerAsync();
        if (owner == null)
            return OwnerNotFound();

        return await _favoriteService.GetListAsync(owner);
    }

    // PUT: api/favorites/markets/5
    // 重複收藏也回 204；只能收藏公開中（已上架、還沒結束）的市集，其他回 404
    [HttpPut("{marketId:int}")]
    public async Task<IActionResult> Add(int marketId)
    {
        FavoriteService.Owner? owner = await GetOwnerAsync();
        if (owner == null)
            return OwnerNotFound();

        if (!await _favoriteService.AddAsync(owner, marketId))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這場市集");

        return NoContent();
    }

    // DELETE: api/favorites/markets/5
    // 本來就沒收藏也回 204
    [HttpDelete("{marketId:int}")]
    public async Task<IActionResult> Remove(int marketId)
    {
        FavoriteService.Owner? owner = await GetOwnerAsync();
        if (owner == null)
            return OwnerNotFound();

        await _favoriteService.RemoveAsync(owner, marketId);
        return NoContent();
    }

    private ObjectResult OwnerNotFound()
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到會員或攤商資料");
    }

    // MemberOrVendorAuthorize 已確認 Session 有登入者，身分是一般會員或攤商
    private Task<FavoriteService.Owner?> GetOwnerAsync()
    {
        ISession session = HttpContext.Session;
        return _favoriteService.GetOwnerAsync(
            session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value,
            session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID)!.Value);
    }
}
