using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class LessonVocabularyRepository : ILessonVocabularyRepository
{
    private readonly FsaDbContext _context;

    public LessonVocabularyRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<LessonVocabulary>> GetByLessonAsync(int lessonId, CancellationToken ct = default)
        => await _context.LessonVocabularies
            .AsNoTracking()
            .Where(v => v.LessonId == lessonId)
            .OrderBy(v => v.SortOrder)
            .ToListAsync(ct);

    public async Task<LessonVocabulary?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking
            ? _context.LessonVocabularies.AsNoTracking()
            : _context.LessonVocabularies.AsQueryable();

        return await query.FirstOrDefaultAsync(v => v.Id == id, ct);
    }

    public async Task AddAsync(LessonVocabulary vocabulary, CancellationToken ct = default)
        => await _context.LessonVocabularies.AddAsync(vocabulary, ct);

    public async Task AddRangeAsync(IEnumerable<LessonVocabulary> vocabularies, CancellationToken ct = default)
        => await _context.LessonVocabularies.AddRangeAsync(vocabularies, ct);

    public void Remove(LessonVocabulary vocabulary)
        => _context.LessonVocabularies.Remove(vocabulary);
}
