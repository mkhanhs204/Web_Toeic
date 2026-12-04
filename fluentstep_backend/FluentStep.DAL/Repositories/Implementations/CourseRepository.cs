using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class CourseRepository : ICourseRepository
{
    private readonly FsaDbContext _context;

    public CourseRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Course>> GetAllAsync(CancellationToken ct = default)
        => await _context.Courses.AsNoTracking().ToListAsync(ct);

    public async Task<List<Course>> GetPublishedByExamTypeAsync(ExamType examType, CancellationToken ct = default)
        => await _context.Courses
            .AsNoTracking()
            .Where(c => c.ExamType == examType && c.IsPublished)
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

    public async Task<Course?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Courses.AsNoTracking() : _context.Courses.AsQueryable();
        return await query.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Course?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public async Task<Course?> GetWithDetailsAsync(int id, CancellationToken ct = default)
        => await _context.Courses
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.Levels)
                .ThenInclude(l => l.Lessons)
                    .ThenInclude(les => les.Sections)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Course?> GetFirstWithDetailsAsync(CancellationToken ct = default)
        => await _context.Courses
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.Levels)
                .ThenInclude(l => l.Lessons)
                    .ThenInclude(les => les.Sections)
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(ct);

    public async Task<int> CountAsync(CancellationToken ct = default)
        => await _context.Courses.CountAsync(ct);

    public async Task AddAsync(Course course, CancellationToken ct = default)
        => await _context.Courses.AddAsync(course, ct);

    public void Remove(Course course)
        => _context.Courses.Remove(course);
}
