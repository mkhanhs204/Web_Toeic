using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class SectionRepository : ISectionRepository
{
    private readonly FsaDbContext _context;

    public SectionRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Section>> GetAllAsync(CancellationToken ct = default)
        => await _context.Sections.AsNoTracking().OrderBy(s => s.SortOrder).ToListAsync(ct);

    public async Task<Section?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Sections.AsNoTracking() : _context.Sections.AsQueryable();
        return await query.FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<List<Section>> GetByLessonOrderedAsync(int lessonId, CancellationToken ct = default)
        => await _context.Sections
            .AsNoTracking()
            .Where(s => s.LessonId == lessonId)
            .OrderBy(s => s.SortOrder)
            .ToListAsync(ct);

    public async Task<List<Section>> GetOthersByLessonOrderedAsync(int lessonId, int excludeSectionId, CancellationToken ct = default)
        => await _context.Sections
            .Where(s => s.LessonId == lessonId && s.Id != excludeSectionId)
            .OrderBy(s => s.SortOrder)
            .ToListAsync(ct);

    public async Task<int> CountByCourseAsync(int courseId, CancellationToken ct = default)
        => await _context.Sections.CountAsync(s => s.Lesson.Level.CourseId == courseId, ct);

    public async Task AddAsync(Section section, CancellationToken ct = default)
        => await _context.Sections.AddAsync(section, ct);

    public async Task AddRangeAsync(IEnumerable<Section> sections, CancellationToken ct = default)
        => await _context.Sections.AddRangeAsync(sections, ct);

    public void Remove(Section section)
        => _context.Sections.Remove(section);
}
