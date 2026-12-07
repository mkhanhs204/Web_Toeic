using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = Roles.Admin)]
public class LessonBundleController : ControllerBase
{
    private readonly ILessonBundleService _service;

    public LessonBundleController(ILessonBundleService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<ActionResult<ApiResponse<object>>> Create(
        [FromBody] CreateLessonBundleDto dto,
        CancellationToken ct)
    {
        var lessonId = await _service.CreateLessonBundleAsync(dto, ct);
        return Ok(ApiResponse<object>.Ok(
            new { message = "Lesson + Sections created successfully", lessonId },
            "Lesson + Sections created successfully"));
    }
}
