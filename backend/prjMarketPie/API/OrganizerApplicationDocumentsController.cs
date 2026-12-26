using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 主辦方審核報名時看攤商的文件（f3 寫 API，f2 的「報名詳細」頁呼叫）
// 只能讀「報到自己市集」的報名；/api/organizer/applications 這個前綴和 f2 的報名管理 API 共用
[Route("api/organizer/applications/{applicationId:int}/documents")]
[ApiController]
[OrganizerAuthorize]
public class OrganizerApplicationDocumentsController : ControllerBase
{
    private readonly VendorDocumentService _documentService;

    public OrganizerApplicationDocumentsController(VendorDocumentService documentService)
    {
        _documentService = documentService;
    }

    // GET: api/organizer/applications/5/documents
    // 這筆報名的分類應附的文件與狀態
    [HttpGet]
    public async Task<ActionResult<List<DocumentStatusDTO>>> GetDocuments(int applicationId)
    {
        List<DocumentStatusDTO>? documents = await _documentService.GetForOrganizerAsync(GetAccountId(), applicationId);
        if (documents == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這筆報名");

        return documents;
    }

    // GET: api/organizer/applications/5/documents/1/file
    [HttpGet("{documentTypeId:int}/file")]
    public async Task<IActionResult> GetFile(int applicationId, int documentTypeId)
    {
        string? path = await _documentService.GetFilePathForOrganizerAsync(GetAccountId(), applicationId, documentTypeId);
        if (path == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這份文件的檔案");

        return PhysicalFile(path, DocumentFileService.GetContentType(path));
    }

    // OrganizerAuthorize 已確認 Session 有登入者
    private int GetAccountId()
    {
        return HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
    }
}
