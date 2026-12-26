using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台「我的攤位」：攤商只能讀取、修改自己的攤位，網址不帶 vendorId，從 Session 認人
[Route("api/vendor/stall")]
[ApiController]
[VendorAuthorize]
public class VendorStallController : ControllerBase
{
    private readonly VendorStallService _stallService;

    public VendorStallController(VendorStallService stallService)
    {
        _stallService = stallService;
    }

    // GET: api/vendor/stall
    [HttpGet]
    public async Task<ActionResult<VendorStallDTO>> GetStall()
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        return await _stallService.GetStallAsync(vendor);
    }

    // PUT: api/vendor/stall
    // 整包更新基本資料、分類、攤位照片、商品，回傳更新後的完整資料
    [HttpPut]
    public async Task<ActionResult<VendorStallDTO>> PutStall(VendorStallUpdateDTO dto)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        Dictionary<string, string[]> errors = await _stallService.UpdateStallAsync(vendor, dto);
        if (errors.Count > 0)
        {
            foreach (KeyValuePair<string, string[]> error in errors)
            {
                foreach (string message in error.Value)
                    ModelState.AddModelError(error.Key, message);
            }
            return ApiValidationResponse.Create(ModelState);
        }

        return await _stallService.GetStallAsync(vendor);
    }

    // VendorAuthorize 已確認 Session 有登入者
    private int GetAccountId()
    {
        return HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
    }
}
