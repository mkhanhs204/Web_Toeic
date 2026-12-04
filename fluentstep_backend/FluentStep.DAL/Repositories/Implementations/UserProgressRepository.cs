using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class UserProgressRepository : IUserProgressRepository
{
    private readonly FsaDbContext _context;

    public UserProgressRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<UserSectionProgress?> GetByUserAndSectionAsync(
        int userId,
        int sectionId,
        bool asNoTracking = true,
        CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.UserSectionProgresses.AsNoTracking() : _context.UserSectionProgresses.AsQueryable();
        return await query.FirstOrDefaultAsync(
            x => x.UserId == userId && x.SectionId == sectionId,
            ct);
    }

    public async Task<List<UserSectionProgress>> GetByUserAndCourseAsync(int userId, int courseId, CancellationToken ct = default)
        => await _context.UserSectionProgresses
            .AsNoTracking()
            .Include(x => x.Section)
                .ThenInclude(s => s.Lesson)
            .Where(x => x.UserId == userId && x.Section.Lesson.Level.CourseId == courseId)
            .ToListAsync(ct);

    public async Task<List<UserSectionProgress>> GetByUserAndLessonAsync(int userId, int lessonId, CancellationToken ct = default)
        => await _context.UserSectionProgresses
            .AsNoTracking()
            .Include(x => x.Section)
                .ThenInclude(s => s.Lesson)
            .Where(x => x.UserId == userId && x.Section.LessonId == lessonId)
            .ToListAsync(ct);

    public async Task<int> CountCompletedByCourseAsync(int userId, int courseId, CancellationToken ct = default)
        => await _context.UserSectionProgresses
            .CountAsync(
                x => x.UserId == userId && x.IsCompleted && x.Section.Lesson.Level.CourseId == courseId,
                ct);

    public async Task AddAsync(UserSectionProgress progress, CancellationToken ct = default)
        => await _context.UserSectionProgresses.AddAsync(progress, ct);
}
