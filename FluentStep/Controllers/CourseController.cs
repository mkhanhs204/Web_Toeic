using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _service;
        private readonly FsaDbContext _context;

        public CourseController(ICourseService service, FsaDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _service.GetAllAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _service.GetByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseDTOs dto)
        {
            var course = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseDTOs dto)
        {
            var course = await _service.UpdateAsync(id, dto);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        [HttpGet("{id}/details")]
        public async Task<ActionResult> GetCourseWithDetails(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Levels)
                        .ThenInclude(l => l.Lessons)
                            .ThenInclude(les => les.Sections)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (course == null) return NotFound(new { message = $"Không tìm thấy course với ID {id}" });

                return Ok(new
                {
                    id = course.Id,
                    title = course.Title,
                    description = course.Description,
                    thumbnail = course.Thumbnail,
                    levels = course.Levels?.OrderBy(l => l.Sort_Order).Select(l => new
                    {
                        id = l.Id,
                        title = l.Title,
                        description = l.Description,
                        difficulty = l.Difficulty,
                        sort_Order = l.Sort_Order,
                        lessons = l.Lessons?.OrderBy(les => les.Sort_Order).Select(les => new
                        {
                            id = les.Id,
                            title = les.Title,
                            sort_Order = les.Sort_Order,
                            sections = les.Sections?.OrderBy(s => s.Sort_Order).Select(s => new
                            {
                                id = s.Id,
                                title = s.Title,
                                video_Url = s.Video_Url,
                                theory_Content = s.Theory_Content,
                                sort_Order = s.Sort_Order,
                                duration = s.Duration
                            }).ToList()
                        }).ToList()
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy chi tiết course", error = ex.Message });
            }
        }

        /// <summary>
        /// Lấy course đầu tiên với đầy đủ chi tiết (helper endpoint)
        /// GET: api/Courses/first/details
        /// </summary>
        [HttpGet("first/details")]
        public async Task<ActionResult> GetFirstCourseWithDetails()
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Levels)
                        .ThenInclude(l => l.Lessons)
                            .ThenInclude(les => les.Sections)
                    .FirstOrDefaultAsync();

                if (course == null) return NotFound(new { message = "Không tìm thấy course nào trong database" });

                return Ok(new
                {
                    id = course.Id,
                    title = course.Title,
                    description = course.Description,
                    thumbnail = course.Thumbnail,
                    levels = course.Levels?.OrderBy(l => l.Sort_Order).Select(l => new
                    {
                        id = l.Id,
                        title = l.Title,
                        description = l.Description,
                        difficulty = l.Difficulty,
                        sort_Order = l.Sort_Order,
                        lessons = l.Lessons?.OrderBy(les => les.Sort_Order).Select(les => new
                        {
                            id = les.Id,
                            title = les.Title,
                            sort_Order = les.Sort_Order,
                            sections = les.Sections?.OrderBy(s => s.Sort_Order).Select(s => new
                            {
                                id = s.Id,
                                title = s.Title,
                                video_Url = s.Video_Url,
                                theory_Content = s.Theory_Content,
                                sort_Order = s.Sort_Order,
                                duration = s.Duration
                            }).ToList()
                        }).ToList()
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy course đầu tiên", error = ex.Message });
            }
        }
    }

}
