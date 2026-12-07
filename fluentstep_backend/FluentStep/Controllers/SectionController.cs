using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SectionController : ControllerBase
{
    private readonly ISectionService _service;

    public SectionController(ISectionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<SectionResponseDto>>>> GetAll(CancellationToken ct)
    {
        var sections = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<IEnumerable<SectionResponseDto>>.Ok(sections));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SectionResponseDto>>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<SectionResponseDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<SectionResponseDto>>> Create(
        [FromBody] SectionDto dto,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<SectionResponseDto>.Ok(result, "Section created successfully"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<SectionResponseDto>>> Update(
        int id,
        [FromBody] SectionDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<SectionResponseDto>.Ok(updated, "Section updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("ByLesson/{lessonId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SectionResponseDto>>>> GetByLesson(
        int lessonId,
        CancellationToken ct)
    {
        var sections = await _service.GetByLessonAsync(lessonId, ct);
        return Ok(ApiResponse<IEnumerable<SectionResponseDto>>.Ok(sections));
    }
}
