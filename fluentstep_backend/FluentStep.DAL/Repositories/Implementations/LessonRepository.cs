using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class LessonRepository : ILessonRepository
{
    private readonly FsaDbContext _context;

    public LessonRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Lesson>> GetAllAsync(CancellationToken ct = default)
        => await _context.Lessons.AsNoTracking().OrderBy(l => l.SortOrder).ToListAsync(ct);

    public async Task<Lesson?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Lessons.AsNoTracking() : _context.Lessons.AsQueryable();
        return await query.FirstOrDefaultAsync(l => l.Id == id, ct);
    }

    public async Task<Lesson?> GetWithDetailsAsync(int id, CancellationToken ct = default)
        => await _context.Lessons
            .AsNoTracking()
            .AsSplitQuery()
            .Include(l => l.Sections.OrderBy(s => s.SortOrder))
            .Include(l => l.Vocabularies.OrderBy(v => v.SortOrder))
            .FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<List<Lesson>> GetByLevelAsync(int levelId, CancellationToken ct = default)
        => await _context.Lessons
            .AsNoTracking()
            .Where(l => l.LevelId == levelId)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(ct);

    public async Task<int> GetMaxSortOrderByLevelAsync(int levelId, CancellationToken ct = default)
        => await _context.Lessons
            .Where(l => l.LevelId == levelId)
            .MaxAsync(l => (int?)l.SortOrder, ct) ?? 0;

    public async Task<List<Lesson>> GetOthersByLevelOrderedAsync(int levelId, int excludeLessonId, CancellationToken ct = default)
        => await _context.Lessons
            .Where(l => l.LevelId == levelId && l.Id != excludeLessonId)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(ct);

    public async Task<int> CountAsync(CancellationToken ct = default)
        => await _context.Lessons.CountAsync(ct);

    public async Task AddAsync(Lesson lesson, CancellationToken ct = default)
        => await _context.Lessons.AddAsync(lesson, ct);

    public void Remove(Lesson lesson)
        => _context.Lessons.Remove(lesson);
}
