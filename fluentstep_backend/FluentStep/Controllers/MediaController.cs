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

    private static readonly HashSet<string> AvatarExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp"
    };

    private const long MaxFileSizeBytes = 25 * 1024 * 1024; // 25 MB
    private const long MaxAvatarSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;

    public MediaController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("upload")]
    [Authorize(Roles = "admin")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public Task<ActionResult<ApiResponse<object>>> Upload(
        IFormFile? file,
        [FromQuery] string category = "documents",
        CancellationToken ct = default)
        => SaveUploadedFileAsync(
            file,
            category,
            AllowedExtensions,
            MaxFileSizeBytes,
            "Định dạng tệp không được hỗ trợ. Chỉ chấp nhận PDF, MP3/WAV/M4A và PNG/JPG/WEBP.",
            ct);

    [HttpPost("upload-avatar")]
    [Authorize]
    [RequestSizeLimit(MaxAvatarSizeBytes)]
    public Task<ActionResult<ApiResponse<object>>> UploadAvatar(
        IFormFile? file,
        CancellationToken ct = default)
        => SaveUploadedFileAsync(
            file,
            "avatars",
            AvatarExtensions,
            MaxAvatarSizeBytes,
            "Ảnh đại diện chỉ chấp nhận định dạng PNG, JPG, JPEG hoặc WEBP.",
            ct);

    private async Task<ActionResult<ApiResponse<object>>> SaveUploadedFileAsync(
        IFormFile? file,
        string category,
        HashSet<string> allowedExtensions,
        long maxSizeBytes,
        string unsupportedExtMessage,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("Vui lòng chọn tệp để tải lên."));

        if (file.Length > maxSizeBytes)
            return BadRequest(ApiResponse<object>.Fail($"Kích thước tệp vượt quá giới hạn {maxSizeBytes / (1024 * 1024)} MB."));

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
            return BadRequest(ApiResponse<object>.Fail(unsupportedExtMessage));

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
