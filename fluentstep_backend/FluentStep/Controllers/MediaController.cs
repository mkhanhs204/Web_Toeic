using FluentStep.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".mp3", ".wav", ".m4a", ".ogg", ".png", ".jpg", ".jpeg", ".webp"
    };

    private const long MaxFileSizeBytes = 25 * 1024 * 1024; // 25 MB

    private readonly IWebHostEnvironment _env;

    public MediaController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("upload")]
    [Authorize(Roles = "admin")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<ApiResponse<object>>> Upload(
        IFormFile? file,
        [FromQuery] string category = "documents",
        CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("Vui lòng chọn tệp để tải lên."));

        if (file.Length > MaxFileSizeBytes)
            return BadRequest(ApiResponse<object>.Fail("Kích thước tệp vượt quá giới hạn 25 MB."));

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            return BadRequest(ApiResponse<object>.Fail("Định dạng tệp không được hỗ trợ. Chỉ chấp nhận PDF, MP3/WAV/M4A và PNG/JPG/WEBP."));

        var safeCategory = new string(category
            .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
            .ToArray())
            .ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(safeCategory))
            safeCategory = "documents";

        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var targetDir = Path.Combine(webRoot, "uploads", safeCategory);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var filePath = Path.Combine(targetDir, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, ct);
        }

        var relativePath = $"/uploads/{safeCategory}/{fileName}";
        var fullUrl = $"{Request.Scheme}://{Request.Host}{relativePath}";

        return Ok(ApiResponse<object>.Ok(new
        {
            url = fullUrl,
            relativePath,
            fileName = file.FileName,
            size = file.Length
        }, "Tải tệp lên thành công."));
    }
}
