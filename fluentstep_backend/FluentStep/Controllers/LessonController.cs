using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonController : ControllerBase
{
    private readonly ILessonService _service;

    public LessonController(ILessonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<LessonResponseDto>>>> GetAll(CancellationToken ct)
    {
        var lessons = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<IEnumerable<LessonResponseDto>>.Ok(lessons));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<LessonResponseDto>>> GetById(int id, CancellationToken ct)
    {
        var lesson = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<LessonResponseDto>.Ok(lesson));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LessonResponseDto>>> Create(
        [FromBody] LessonDtos dto,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<LessonResponseDto>.Ok(result, "Lesson created successfully"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LessonResponseDto>>> Update(
        int id,
        [FromBody] LessonDtos dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<LessonResponseDto>.Ok(updated, "Lesson updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("ByLevel/{levelId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LessonResponseDto>>>> GetByLevel(
        int levelId,
        CancellationToken ct)
    {
        var lessons = await _service.GetByLevelAsync(levelId, ct);
        return Ok(ApiResponse<IEnumerable<LessonResponseDto>>.Ok(lessons));
    }

    [HttpGet("{lessonId:int}/vocabularies")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LessonVocabularyDto>>>> GetVocabularies(
        int lessonId,
        CancellationToken ct)
    {
        var items = await _service.GetVocabulariesAsync(lessonId, ct);
        return Ok(ApiResponse<IEnumerable<LessonVocabularyDto>>.Ok(items));
    }

    [HttpPost("{lessonId:int}/vocabularies")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LessonVocabularyDto>>> AddVocabulary(
        int lessonId,
        [FromBody] LessonVocabularyUpsertDto dto,
        CancellationToken ct)
    {
        var created = await _service.AddVocabularyAsync(lessonId, dto, ct);
        return Ok(ApiResponse<LessonVocabularyDto>.Ok(created, "Vocabulary added successfully"));
    }

    [HttpPut("vocabularies/{vocabId:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<LessonVocabularyDto>>> UpdateVocabulary(
        int vocabId,
        [FromBody] LessonVocabularyUpsertDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateVocabularyAsync(vocabId, dto, ct);
        return Ok(ApiResponse<LessonVocabularyDto>.Ok(updated, "Vocabulary updated successfully"));
    }

    [HttpDelete("vocabularies/{vocabId:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteVocabulary(int vocabId, CancellationToken ct)
    {
        await _service.DeleteVocabularyAsync(vocabId, ct);
        return NoContent();
    }
}
