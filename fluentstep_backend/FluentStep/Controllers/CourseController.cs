using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Data;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _service;
    private readonly SendData _seedData;
    private readonly ICacheService _cacheService;

    public CourseController(ICourseService service, SendData seedData, ICacheService cacheService)
    {
        _service = service;
        _seedData = seedData;
        _cacheService = cacheService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CourseResponseDto>>>> GetAll(CancellationToken ct)
    {
        var courses = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<IEnumerable<CourseResponseDto>>.Ok(courses));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetById(int id, CancellationToken ct)
    {
        var course = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<CourseResponseDto>.Ok(course));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<CourseResponseDto>>> Create(
        [FromBody] CourseDTOs dto,
        CancellationToken ct)
    {
        var course = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            ApiResponse<CourseResponseDto>.Ok(course, "Course created successfully"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<CourseResponseDto>>> Update(
        int id,
        [FromBody] CourseDTOs dto,
        CancellationToken ct)
    {
        var course = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<CourseResponseDto>.Ok(course, "Course updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<ApiResponse<CourseDetailsDto>>> GetCourseWithDetails(int id, CancellationToken ct)
    {
        var details = await _service.GetCourseDetailsAsync(id, ct);
        return Ok(ApiResponse<CourseDetailsDto>.Ok(details));
    }

    [HttpGet("first/details")]
    public async Task<ActionResult<ApiResponse<CourseDetailsDto>>> GetFirstCourseWithDetails(CancellationToken ct)
    {
        var details = await _service.GetFirstCourseDetailsAsync(ct);
        return Ok(ApiResponse<CourseDetailsDto>.Ok(details));
    }

    [HttpPost("seed-drive-outline")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<ApiResponse<DriveOutlineSeedResult>>> SeedDriveOutline(CancellationToken ct)
    {
        var result = await _seedData.SeedDriveOutlineAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
        await _cacheService.RemoveByPrefixAsync("levels:", ct);
        await _cacheService.RemoveByPrefixAsync("tests:", ct);
        return Ok(ApiResponse<DriveOutlineSeedResult>.Ok(
            result,
            $"Đã đồng bộ cấu trúc TOEIC PREP (+{result.LevelsCreated} học phần mới, +{result.LessonsCreated} bài mới, chuyển {result.LessonsMoved} bài, +{result.SectionsCreated} phần học, +{result.TestsCreated} đề, dọn {result.LegacyItemsCleaned} mục cũ)."));
    }
}
