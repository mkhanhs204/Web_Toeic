using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class TestRepository : ITestRepository
{
    private readonly FsaDbContext _context;

    public TestRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Test>> GetAllActiveAsync(CancellationToken ct = default)
        => await _context.Tests
            .AsNoTracking()
            .Where(t => t.IsPublished)
            .ToListAsync(ct);

    public async Task<List<Test>> GetActiveByCourseAsync(int courseId, CancellationToken ct = default)
        => await _context.Tests
            .AsNoTracking()
            .Where(t => (t.CourseId == courseId || (t.Level != null && t.Level.CourseId == courseId)) && t.IsPublished)
            .ToListAsync(ct);

    public async Task<List<Test>> GetActiveByLessonAsync(int lessonId, CancellationToken ct = default)
        => await _context.Tests
            .AsNoTracking()
            .Where(t => t.LessonId == lessonId && t.IsPublished)
            .ToListAsync(ct);

    public async Task<List<Test>> GetActiveByLevelAsync(int levelId, CancellationToken ct = default)
        => await _context.Tests
            .AsNoTracking()
            .Where(t => t.LevelId == levelId && t.IsPublished && (t.LessonId == null || t.LessonId == 0))
            .ToListAsync(ct);

    public async Task<Test?> GetByIdAsync(int id, bool activeOnly = true, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Tests.AsNoTracking() : _context.Tests.AsQueryable();
        if (activeOnly)
            query = query.Where(t => t.IsPublished);

        return await query.FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<Test?> GetWithQuestionsAndAnswersAsync(int id, bool activeOnly = true, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Tests.AsNoTracking() : _context.Tests.AsQueryable();
        if (activeOnly)
            query = query.Where(t => t.IsPublished);

        return await query
            .AsSplitQuery()
            .Include(t => t.QuestionGroups.OrderBy(g => g.PartNumber).ThenBy(g => g.SortOrder))
                .ThenInclude(g => g.Questions.OrderBy(q => q.QuestionNumber))
                    .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default)
        => await _context.Tests.CountAsync(ct);

    public async Task AddAsync(Test test, CancellationToken ct = default)
        => await _context.Tests.AddAsync(test, ct);

    public void RemoveQuestionGroupsAndChildren(IEnumerable<QuestionGroup> groups)
    {
        var groupList = groups.ToList();
        var questions = groupList.SelectMany(g => g.Questions).ToList();
        var answers = questions.SelectMany(q => q.Answers).ToList();

        if (answers.Count > 0)
            _context.Answers.RemoveRange(answers);
        if (questions.Count > 0)
            _context.Questions.RemoveRange(questions);
        if (groupList.Count > 0)
            _context.QuestionGroups.RemoveRange(groupList);
    }
}
