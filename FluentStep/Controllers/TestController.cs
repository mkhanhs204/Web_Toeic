using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Service;
using FluentStep.DAL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FluentStep.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ITestService _service;
        private readonly FsaDbContext _context;

        public TestController(ITestService service, FsaDbContext context)
        {
            _service = service;
            _context = context;
        }

        // API để upload bài kiểm tra với câu hỏi và câu trả lời
        [HttpPost("courses/{courseId}/levels/{levelId}/lessons/{lessonId}/tests/upload")]
        public async Task<IActionResult> UploadTest(int courseId, int levelId, int lessonId, [FromBody] TestUploadDto testData)
        {
            // Kiểm tra xem bài kiểm tra có dữ liệu câu hỏi không
            if (testData?.Questions == null || testData.Questions.Count == 0)
            {
                return BadRequest("No questions provided in the test data.");
            }

            // Gọi service để xử lý và tạo bài kiểm tra mới
            var testDetail = await _service.UploadTestAsync(testData, courseId, levelId, lessonId);

            // Trả về thông tin bài kiểm tra vừa được tạo
            return Ok(testDetail);
        }
        // GET api/test
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tests = await _service.GetAllAsync();
            return Ok(tests);
        }

        // GET api/test/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var test = await _service.GetByIdAsync(id);
            if (test == null) return NotFound();
            return Ok(test);
        }

        // GET api/test/lesson/10  -> tất cả test của 1 lesson
        [HttpGet("lesson/{lessonId:int}")]
        public async Task<IActionResult> GetByLesson(int lessonId)
        {
            var list = await _service.GetByLessonAsync(lessonId);
            return Ok(list);
        }

        // GET api/test/level/3  -> tất cả test của 1 level
        [HttpGet("level/{levelId:int}")]
        public async Task<IActionResult> GetByLevel(int levelId)
        {
            var list = await _service.GetByLevelAsync(levelId);
            return Ok(list);
        }

        // POST api/test
        // Body: TestCreateDto (bắt buộc có CourseId, chọn 1 trong 2: LessonId hoặc LevelId)
        
        // PUT api/test/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TestUploadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto);
            return Ok(updated);
        }

        // DELETE api/test/5  (soft delete: IsActive = false)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("details/{id}")]
        public async Task<ActionResult<TestUploadDto>> GetTest(int id)
        {
            // Lấy test theo Id kèm theo questions và answers
            var test = await _context.Tests
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
                return NotFound();

            // Map entity sang DTO
            var dto = new TestUploadDto
            {
                Title = test.Title,
                TimeLimit = test.TimeLimit,
                Description = test.Description,
                Level_Id = (int)test.Level_Id,
                Lesson_Id = test.Lesson_Id,
                Questions = test.Questions.Select(q => new QuestionDto
                {
                    Id = q.Id,
                    QuestionText = q.Question_Text,
                    Answers = q.Answers.Select(a => new AnswerDto
                    {
                        Id = a.Id,
                        AnswerText = a.Answer_Text,
                        IsCorrect = a.Is_Correct
                    }).ToList()
                }).ToList()
            };

            return Ok(dto);
        }

    }
}
