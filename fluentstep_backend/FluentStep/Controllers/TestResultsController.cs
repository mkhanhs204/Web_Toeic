using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TestResultsController : ControllerBase
{
    private readonly ITestResultService _testResultService;

    public TestResultsController(ITestResultService testResultService)
    {
        _testResultService = testResultService;
    }

    [HttpPost("submit-test-result")]
    public async Task<ActionResult<ApiResponse<object>>> SubmitTestResult(
        [FromBody] TestResultDTO testResultDTO,
        CancellationToken ct)
    {
        var testResultId = await _testResultService.SaveTestResultAsync(testResultDTO, ct);
        return Ok(ApiResponse<object>.Ok(
            new { message = "Test result submitted successfully", testResultId },
            "Test result submitted successfully"));
    }

    [HttpGet("{testResultId:int}")]
    public async Task<ActionResult<ApiResponse<TestResultDTO>>> GetTestResultById(
        int testResultId,
        CancellationToken ct)
    {
        var testResult = await _testResultService.GetTestResultByIdAsync(testResultId, ct);
        return Ok(ApiResponse<TestResultDTO>.Ok(testResult));
    }

    [HttpGet("by-user-and-test")]
    public async Task<ActionResult<ApiResponse<TestResultDTO>>> GetByUserAndTest(
        int userId,
        int testId,
        CancellationToken ct)
    {
        var result = await _testResultService.GetByUserAndTestAsync(userId, testId, ct);
        return Ok(ApiResponse<TestResultDTO>.Ok(result));
    }

    [HttpPut("update-test-result")]
    public async Task<IActionResult> UpdateTestResult(
        [FromBody] TestResultDTO dto,
        CancellationToken ct)
    {
        await _testResultService.UpdateTestResultAsync(dto, ct);
        return NoContent();
    }
}
