using Microsoft.AspNetCore.Mvc;
using SmartModerator.Services;

namespace SmartModerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModerationController : ControllerBase
{
    private readonly ModerationService _moderationService;

    public ModerationController(ModerationService moderationService)
    {
        _moderationService = moderationService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")] 
    public async Task<IActionResult> Upload(IFormFile file, [FromForm] string comment)
    {
        if (file == null || file.Length == 0) return BadRequest("File is empty");
        
        var result = await _moderationService.ScanContentAsync(file, comment);
        return Ok(result);
    }
}