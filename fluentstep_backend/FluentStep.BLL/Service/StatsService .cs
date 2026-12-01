using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.BLL.Service
{
    public class StatsService : IStatsService
    {
        private readonly FsaDbContext _context;

        public StatsService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalCourses = await _context.Courses.CountAsync();
            var totalLessons = await _context.Lessons.CountAsync();
            var totalUsers = await _context.Users
                                    .Where(u => u.Role != "admin")
                                    .CountAsync();
            var totalTests = await _context.Tests.CountAsync();

            return new DashboardStatsDto
            {
                TotalCourses = totalCourses,
                TotalLessons = totalLessons,
                TotalUsers = totalUsers,
                TotalTest = totalTests
            };
        }
    }
}
