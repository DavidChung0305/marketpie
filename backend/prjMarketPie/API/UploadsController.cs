using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 圖片上傳：前台選完圖片先上傳拿到網址，再把網址放進攤位資料一起 PUT
[Route("api/uploads")]
[ApiController]
[VendorAuthorize]
public class UploadsController : ControllerBase
{
    private readonly VendorStallService _stallService;
    private readonly ImageUploadService _imageService;

    public UploadsController(VendorStallService stallService, ImageUploadService imageService)
    {
        _stallService = stallService;
        _imageService = imageService;
    }

    // POST: api/uploads/images（multipart/form-data，欄位名稱 file）
    [HttpPost("images")]
    // 比 5MB 寬鬆：5~10MB 的檔案由 Service 回傳中文錯誤訊息，超過 10MB 直接擋下
    [RequestSizeLimit(ImageUploadService.MaxFileSize * 2)]
    public async Task<ActionResult<ImageUploadDTO>> PostImage(IFormFile? file)
    {
        int accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
        Vendor? vendor = await _stallService.GetVendorByAccountIdAsync(accountId);
        if (vendor == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到攤商資料");

        string? error = await _imageService.ValidateAsync(file);
        if (error != null)
        {
            ModelState.AddModelError("file", error);
            return ApiValidationResponse.Create(ModelState);
        }

        string url = await _imageService.SaveAsync(file!, vendor.VendorId);
        return Created(url, new ImageUploadDTO { Url = url });
    }
}
