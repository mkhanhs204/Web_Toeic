using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserProgressController : ControllerBase
{
    private readonly IUserProgressService _service;

    public UserProgressController(IUserProgressService service)
    {
        _service = service;
    }

    [HttpGet("{userId:int}/course/{courseId:int}")]
    public async Task<ActionResult<ApiResponse<CourseProgressDto>>> GetCourseProgress(
        int userId,
        int courseId,
        CancellationToken ct)
    {
        var result = await _service.GetCourseProgressAsync(userId, courseId, ct);
        return Ok(ApiResponse<CourseProgressDto>.Ok(result));
    }

    [HttpPost("update")]
    public async Task<ActionResult<ApiResponse<UserProgressResponseDto>>> UpdateProgress(
        [FromBody] ProgressUpdateDto dto,
        CancellationToken ct)
    {
        var result = await _service.UpdateProgressAsync(dto, ct);
        return Ok(ApiResponse<UserProgressResponseDto>.Ok(result, "Progress updated successfully"));
    }

    [HttpPost("complete/{userId:int}/{sectionId:int}")]
    public async Task<ActionResult<ApiResponse<object>>> CompleteSection(
        int userId,
        int sectionId,
        CancellationToken ct)
    {
        await _service.CompleteSectionAsync(userId, sectionId, ct);
        return Ok(ApiResponse<object>.Ok(
            new { message = "Section completed." },
            "Section completed."));
    }

    [HttpGet("{userId:int}/lesson/{lessonId:int}")]
    public async Task<ActionResult<ApiResponse<List<UserProgressResponseDto>>>> GetLessonProgress(
        int userId,
        int lessonId,
        CancellationToken ct)
    {
        var result = await _service.GetLessonProgressAsync(userId, lessonId, ct);
        return Ok(ApiResponse<List<UserProgressResponseDto>>.Ok(result));
    }

    [HttpGet("{userId:int}/section/{sectionId:int}")]
    public async Task<ActionResult<ApiResponse<UserProgressResponseDto>>> GetSectionProgress(
        int userId,
        int sectionId,
        CancellationToken ct)
    {
        var result = await _service.GetSectionProgressAsync(userId, sectionId, ct);
        return Ok(ApiResponse<UserProgressResponseDto>.Ok(result));
    }
}
