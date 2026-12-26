using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台「我的申請」：攤商只能讀取自己的報名，網址不帶 vendorId，從 Session 認人
[Route("api/applications")]
[ApiController]
[VendorAuthorize]
public class VendorApplicationsController : ControllerBase
{
    private readonly VendorStallService _stallService;
    private readonly VendorApplicationService _applicationService;

    public VendorApplicationsController(VendorStallService stallService, VendorApplicationService applicationService)
    {
        _stallService = stallService;
        _applicationService = applicationService;
    }

    // GET: api/applications
    [HttpGet]
    public async Task<ActionResult<List<VendorApplicationDTO>>> GetApplications()
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        return await _applicationService.GetApplicationsAsync(vendor);
    }

    // GET: api/applications/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VendorApplicationDTO>> GetApplication(int id)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        VendorApplicationDTO? dto = await _applicationService.GetApplicationAsync(vendor, id);
        if (dto == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這筆報名");

        return dto;
    }

    // GET: api/applications/5/documents/1/file
    // 送出報名時附上的文件：送出當下複製的那份，之後在「我的文件」更新或刪除都不影響
    [HttpGet("{id:int}/documents/{documentTypeId:int}/file")]
    public async Task<IActionResult> GetSubmittedFile(int id, int documentTypeId)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        string? path = await _applicationService.GetSubmittedFilePathAsync(vendor, id, documentTypeId);
        if (path == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這份文件的檔案");

        return PhysicalFile(path, DocumentFileService.GetContentType(path));
    }

    // GET: api/applications/form/5
    // 報名頁資料：市集摘要、可選分類與應附文件、能否報名與原因
    [HttpGet("form/{marketId:int}")]
    public async Task<ActionResult<ApplyFormDTO>> GetForm(int marketId)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        ApplyFormDTO? form = await _applicationService.GetFormAsync(vendor, marketId);
        if (form == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這場市集");

        return form;
    }

    // POST: api/applications
    // 送出報名，回傳新增的報名；條件不符回 409（title 是訊息，code 是原因代碼）
    [HttpPost]
    public async Task<ActionResult<VendorApplicationDTO>> PostApplication(VendorApplicationCreateDTO dto)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        ApplyResult result = await _applicationService.CreateAsync(vendor, dto);
        if (result.Kind != ApplyResult.ResultKind.Success)
            return ToErrorResponse(result);

        VendorApplicationDTO? created = await _applicationService.GetApplicationAsync(vendor, result.ApplicationId);
        return CreatedAtAction(nameof(GetApplication), new { id = result.ApplicationId }, created);
    }

    // DELETE: api/applications/5
    // 取消報名：只有待審核可以取消
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        ApplyResult result = await _applicationService.CancelAsync(vendor, id);
        if (result.Kind != ApplyResult.ResultKind.Success)
            return ToErrorResponse(result);

        return NoContent();
    }

    private ObjectResult ToErrorResponse(ApplyResult result)
    {
        if (result.Kind == ApplyResult.ResultKind.Invalid)
        {
            ModelState.AddModelError(result.Field!, result.Message);
            return ApiValidationResponse.Create(ModelState);
        }
        if (result.Kind == ApplyResult.ResultKind.NotFound)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Message);

        ProblemDetails problem = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = result.Message
        };
        problem.Extensions["code"] = result.Code;
        return Conflict(problem);
    }

    // VendorAuthorize 已確認 Session 有登入者
    private int GetAccountId()
    {
        return HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
    }
}
