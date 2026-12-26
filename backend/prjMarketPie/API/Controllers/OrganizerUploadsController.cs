using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API.Controllers;

[Route("api/organizer/uploads")]
[ApiController]
public class OrganizerUploadsController : ControllerBase
{
    private readonly MarketpiedbContext _context;
    private readonly ImageUploadService _imageService;
    private readonly CCurrentPersonService _currentPersonService;

    public OrganizerUploadsController(
        MarketpiedbContext context,
        ImageUploadService imageService,
        CCurrentPersonService currentPersonService)
    {
        _context = context;
        _imageService = imageService;
        _currentPersonService = currentPersonService;
    }

    // POST: api/organizer/uploads/images
    [HttpPost("images")]
    [RequestSizeLimit(ImageUploadService.MaxFileSize * 2)]
    public async Task<ActionResult<ImageUploadDTO>> PostImage(
        [FromForm] IFormFile? file)
    {
        int? accountId = _currentPersonService.GetAccountId(CEnums.LoginType.User);

        if (accountId == null)
            return Unauthorized(new { message = "請先登入" });

        var organizer = await _context.Organizers
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

        if (organizer == null)
            return StatusCode(403, new
            {
                message = "此帳號沒有主辦方權限"
            });

        string? error = await _imageService.ValidateAsync(file);

        if (error != null)
        {
            return BadRequest(new { message = error });
        }

        string url = await _imageService.SaveOrganizerImageAsync(
            file!,
            organizer.OrganizerId
        );

        return Created(url, new ImageUploadDTO
        {
            Url = url
        });
    }
}
