using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class LessonBundleController : ControllerBase
{
    private readonly ILessonBundleService _service;

    public LessonBundleController(ILessonBundleService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateLessonBundleDto dto)
    {
        try
        {
            var lessonId = await _service.CreateLessonBundleAsync(dto);
            return Ok(new { message = "Lesson + Sections created successfully", lessonId });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
