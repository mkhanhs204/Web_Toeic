using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestResultsController : ControllerBase
    {
        private readonly ITestResultService _testResultService;

        // Inject ITestResultService vào controller
        public TestResultsController(ITestResultService testResultService)
        {
            _testResultService = testResultService;
        }

        [HttpPost("submit-test-result")]
        public async Task<IActionResult> SubmitTestResult([FromBody] TestResultDTO testResultDTO)
        {
            if (testResultDTO == null)
                return BadRequest("Test result data is null.");

            try
            {
                // Gọi service để lưu kết quả test
                var testResultId = await _testResultService.SaveTestResultAsync(testResultDTO);

                return Ok(new { message = "Test result submitted successfully", testResultId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        // GET: api/testresults/{testResultId}
        [HttpGet("{testResultId}")]
        public async Task<IActionResult> GetTestResultById(int testResultId)
        {
            // Assuming that the service retrieves the data by TestResultId
            var testResult = await _testResultService.GetTestResultByIdAsync(testResultId);

            if (testResult == null)
            {
                return NotFound();
            }

            // Return OK with the test result
            return Ok(testResult);
        }


        [HttpGet("by-user-and-test")]
        public async Task<ActionResult<TestResultDTO>> GetByUserAndTest(int userId, int testId)
        {
            var result = await _testResultService.GetByUserAndTestAsync(userId, testId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPut("update-test-result")]
        public async Task<IActionResult> UpdateTestResult([FromBody] TestResultDTO dto)
        {
            if (dto == null)
                return BadRequest();

            var updated = await _testResultService.UpdateTestResultAsync(dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }
    }
}
