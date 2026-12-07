using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ITestService _service;

    public TestController(ITestService service)
    {
        _service = service;
    }

    [HttpPost("courses/{courseId:int}/levels/{levelId:int}/lessons/{lessonId:int}/tests/upload")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<TestDetailDto>>> UploadTest(
        int courseId,
        int levelId,
        int lessonId,
        [FromBody] TestUploadDto testData,
        CancellationToken ct)
    {
        var testDetail = await _service.UploadTestAsync(testData, courseId, levelId, lessonId, ct);
        return Ok(ApiResponse<TestDetailDto>.Ok(testDetail, "Test uploaded successfully"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TestDetailDto>>>> GetAll(CancellationToken ct)
    {
        var tests = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<List<TestDetailDto>>.Ok(tests));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TestDetailDto>>> GetById(int id, CancellationToken ct)
    {
        var test = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<TestDetailDto>.Ok(test));
    }

    [HttpGet("lesson/{lessonId:int}")]
    public async Task<ActionResult<ApiResponse<List<TestDetailDto>>>> GetByLesson(int lessonId, CancellationToken ct)
    {
        var list = await _service.GetByLessonAsync(lessonId, ct);
        return Ok(ApiResponse<List<TestDetailDto>>.Ok(list));
    }

    [HttpGet("level/{levelId:int}")]
    public async Task<ActionResult<ApiResponse<List<TestDetailDto>>>> GetByLevel(int levelId, CancellationToken ct)
    {
        var list = await _service.GetByLevelAsync(levelId, ct);
        return Ok(ApiResponse<List<TestDetailDto>>.Ok(list));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<TestDetailDto>>> Update(
        int id,
        [FromBody] TestUploadDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<TestDetailDto>.Ok(updated, "Test updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("details/{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<TestUploadDto>>> GetTest(int id, CancellationToken ct)
    {
        var dto = await _service.GetDetailsForEditAsync(id, ct);
        return Ok(ApiResponse<TestUploadDto>.Ok(dto));
    }

    [HttpGet("{id:int}/toeic")]
    public async Task<ActionResult<ApiResponse<ToeicTestViewDto>>> GetToeicTest(int id, CancellationToken ct)
    {
        var dto = await _service.GetToeicViewAsync(id, ct);
        return Ok(ApiResponse<ToeicTestViewDto>.Ok(dto));
    }

    [HttpPost("toeic")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<TestDetailDto>>> CreateToeicTest(
        [FromBody] ToeicTestUpsertDto dto,
        CancellationToken ct)
    {
        var created = await _service.CreateToeicTestAsync(dto, ct);
        return Ok(ApiResponse<TestDetailDto>.Ok(created, "TOEIC test created successfully"));
    }

    [HttpPut("{id:int}/toeic")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponse<TestDetailDto>>> UpdateToeicTest(
        int id,
        [FromBody] ToeicTestUpsertDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateToeicTestAsync(id, dto, ct);
        return Ok(ApiResponse<TestDetailDto>.Ok(updated, "TOEIC test updated successfully"));
    }
}
