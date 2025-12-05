using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProgressController : ControllerBase
    {
        private readonly IUserProgressService _service;

        public UserProgressController(IUserProgressService service)
        {
            _service = service;
        }

        // GET: full course progress
        [HttpGet("{userId}/course/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(int userId, int courseId)
        {
            var result = await _service.GetCourseProgressAsync(userId, courseId);
            return Ok(result);
        }

        // UPDATE progress (video time, section, percent)
        [HttpPost("update")]
        public async Task<IActionResult> UpdateProgress([FromBody] ProgressUpdateDto dto)
        {
            var result = await _service.UpdateProgressAsync(dto);
            return Ok(result);
        }

        // COMPLETE section
        [HttpPost("complete/{userId}/{sectionId}")]
        public async Task<IActionResult> CompleteSection(int userId, int sectionId)
        {
            bool ok = await _service.CompleteSectionAsync(userId, sectionId);

            if (!ok)
                return NotFound(new { message = "Progress record not found." });

            return Ok(new { message = "Section completed." });
        }

        // GET: progress for all sections in a lesson
        [HttpGet("{userId}/lesson/{lessonId}")]
        public async Task<IActionResult> GetLessonProgress(int userId, int lessonId)
        {
            var result = await _service.GetLessonProgressAsync(userId, lessonId);
            return Ok(result);
        }

        // GET: progress for a specific section
        [HttpGet("{userId}/section/{sectionId}")]
        public async Task<IActionResult> GetSectionProgress(int userId, int sectionId)
        {
            var result = await _service.GetSectionProgressAsync(userId, sectionId);
            if (result == null)
                return NotFound(new { message = "Progress not found." });
            return Ok(result);
        }
    }

}
