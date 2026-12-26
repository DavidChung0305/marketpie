using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台「我的文件」：攤商只能讀取、上傳自己的文件，網址不帶 vendorId，從 Session 認人
[Route("api/vendor/documents")]
[ApiController]
[VendorAuthorize]
public class VendorDocumentsController : ControllerBase
{
    private readonly VendorStallService _stallService;
    private readonly VendorDocumentService _documentService;

    public VendorDocumentsController(VendorStallService stallService, VendorDocumentService documentService)
    {
        _stallService = stallService;
        _documentService = documentService;
    }

    // GET: api/vendor/documents
    // 我的攤位分類需要的文件與狀態
    [HttpGet]
    public async Task<ActionResult<List<DocumentStatusDTO>>> GetDocuments()
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        return await _documentService.GetMyDocumentsAsync(vendor.VendorId);
    }

    // PUT: api/vendor/documents/1（multipart/form-data：file、documentNo、expiryDate）
    // 上傳或更新，回傳更新後的文件狀態
    [HttpPut("{documentTypeId:int}")]
    // 比 5MB 寬鬆：5~10MB 的檔案由 Service 回傳中文錯誤訊息，超過 10MB 直接擋下
    [RequestSizeLimit(DocumentFileService.MaxFileSize * 2)]
    public async Task<ActionResult<DocumentStatusDTO>> PutDocument(int documentTypeId, [FromForm] VendorDocumentUploadDTO dto)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        DocumentType? type = await _documentService.GetDocumentTypeAsync(documentTypeId);
        if (type == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這種文件");

        Dictionary<string, string[]> errors = await _documentService.SaveAsync(vendor.VendorId, type, dto);
        if (errors.Count > 0)
        {
            foreach (KeyValuePair<string, string[]> error in errors)
            {
                foreach (string message in error.Value)
                    ModelState.AddModelError(error.Key, message);
            }
            return ApiValidationResponse.Create(ModelState);
        }

        List<DocumentStatusDTO> documents = await _documentService.GetMyDocumentsAsync(vendor.VendorId);
        return documents.First(d => d.DocumentTypeId == documentTypeId);
    }

    // DELETE: api/vendor/documents/1
    [HttpDelete("{documentTypeId:int}")]
    public async Task<IActionResult> DeleteDocument(int documentTypeId)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        if (!await _documentService.DeleteAsync(vendor.VendorId, documentTypeId))
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這份文件");

        return NoContent();
    }

    // GET: api/vendor/documents/1/file
    // 檔案不在 wwwroot，只能透過這支 API 讀取
    [HttpGet("{documentTypeId:int}/file")]
    public async Task<IActionResult> GetFile(int documentTypeId)
    {
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(GetAccountId());
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        string? path = await _documentService.GetFilePathAsync(vendor.VendorId, documentTypeId);
        if (path == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這份文件的檔案");

        return PhysicalFile(path, DocumentFileService.GetContentType(path));
    }

    // VendorAuthorize 已確認 Session 有登入者
    private int GetAccountId()
    {
        return HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
    }
}
