using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Repositories.Interfaces;

namespace FluentStep.BLL.Service;

public class StatsService : IStatsService
{
    private readonly IUnitOfWork _unitOfWork;

    public StatsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var totalCourses = await _unitOfWork.Courses.CountAsync(ct);
        var totalLessons = await _unitOfWork.Lessons.CountAsync(ct);
        var totalUsers = await _unitOfWork.Users.CountNonAdminUsersAsync(ct);
        var totalTests = await _unitOfWork.Tests.CountAsync(ct);

        return new DashboardStatsDto
        {
            TotalCourses = totalCourses,
            TotalLessons = totalLessons,
            TotalUsers = totalUsers,
            TotalTest = totalTests
        };
    }
}
