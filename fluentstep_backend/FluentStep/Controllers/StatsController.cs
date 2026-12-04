using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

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
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetDashboardStats(CancellationToken ct)
    {
        var stats = await _statsService.GetDashboardStatsAsync(ct);
        return Ok(ApiResponse<DashboardStatsDto>.Ok(stats));
    }
}
