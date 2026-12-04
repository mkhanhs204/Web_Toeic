using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class LevelRepository : ILevelRepository
{
    private readonly FsaDbContext _context;

    public LevelRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Level>> GetAllAsync(CancellationToken ct = default)
        => await _context.Levels.AsNoTracking().OrderBy(l => l.SortOrder).ToListAsync(ct);

    public async Task<Level?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Levels.AsNoTracking() : _context.Levels.AsQueryable();
        return await query.FirstOrDefaultAsync(l => l.Id == id, ct);
    }

    public async Task<List<Level>> GetByCourseAsync(int courseId, CancellationToken ct = default)
        => await _context.Levels
            .AsNoTracking()
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(ct);

    public async Task<int> GetMaxSortOrderByCourseAsync(int courseId, CancellationToken ct = default)
        => await _context.Levels
            .Where(l => l.CourseId == courseId)
            .MaxAsync(l => (int?)l.SortOrder, ct) ?? 0;

    public async Task<List<Level>> GetOthersByCourseOrderedAsync(int courseId, int excludeLevelId, CancellationToken ct = default)
        => await _context.Levels
            .Where(l => l.CourseId == courseId && l.Id != excludeLevelId)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(ct);

    public async Task AddAsync(Level level, CancellationToken ct = default)
        => await _context.Levels.AddAsync(level, ct);
}
