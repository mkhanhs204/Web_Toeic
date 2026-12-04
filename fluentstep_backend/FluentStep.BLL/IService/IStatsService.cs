using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface IStatsService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);
}
