using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LevelController : ControllerBase
{
    private readonly ILevelService _service;

    public LevelController(ILevelService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<LevelResponseDto>>>> GetAll(CancellationToken ct)
    {
        var levels = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<IEnumerable<LevelResponseDto>>.Ok(levels));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<LevelResponseDto>>> GetById(int id, CancellationToken ct)
    {
        var level = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<LevelResponseDto>.Ok(level));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LevelResponseDto>>> Create(
        [FromBody] LevelCreateDto dto,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<LevelResponseDto>.Ok(result, "Level created successfully"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LevelResponseDto>>> Update(
        int id,
        [FromBody] LevelUpdateDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<LevelResponseDto>.Ok(updated, "Level updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("ByCourse/{courseId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LevelResponseDto>>>> GetByCourse(
        int courseId,
        CancellationToken ct)
    {
        var levels = await _service.GetByCourseAsync(courseId, ct);
        return Ok(ApiResponse<IEnumerable<LevelResponseDto>>.Ok(levels));
    }

    [HttpPut("restore/{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<object>>> Restore(int id, CancellationToken ct)
    {
        await _service.RestoreAsync(id, ct);
        return Ok(ApiResponse<object>.Ok(
            new { message = "Level restored successfully" },
            "Level restored successfully"));
    }
}
