using FluentStep.BLL.IService;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public StatsController(IStatsService statsService)
        {
            _statsService = statsService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _statsService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}