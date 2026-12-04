using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class TestResultRepository : ITestResultRepository
{
    private readonly FsaDbContext _context;

    public TestResultRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<TestResult?> GetByIdWithAnswersAsync(int testResultId, CancellationToken ct = default)
        => await _context.TestResults
            .AsNoTracking()
            .Include(tr => tr.TestAnswers)
            .FirstOrDefaultAsync(tr => tr.Id == testResultId, ct);

    public async Task<TestResult?> GetByUserAndTestAsync(int userId, int testId, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.TestResults.AsNoTracking() : _context.TestResults.AsQueryable();
        return await query
            .Include(tr => tr.TestAnswers)
            .OrderByDescending(tr => tr.SubmittedAt)
            .FirstOrDefaultAsync(tr => tr.UserId == userId && tr.TestId == testId, ct);
    }

    public async Task<List<TestResult>> GetHistoryByUserAsync(int userId, int take = 20, CancellationToken ct = default)
        => await _context.TestResults
            .AsNoTracking()
            .Where(tr => tr.UserId == userId)
            .OrderByDescending(tr => tr.SubmittedAt)
            .Take(take)
            .ToListAsync(ct);

    public async Task<Dictionary<int, TestAttemptStats>> GetAttemptStatsByTestIdsAsync(
        IEnumerable<int> testIds,
        CancellationToken ct = default)
    {
        var ids = testIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<int, TestAttemptStats>();

        var rows = await _context.TestResults
            .AsNoTracking()
            .Where(r => ids.Contains(r.TestId))
            .GroupBy(r => r.TestId)
            .Select(g => new TestAttemptStats(
                g.Key,
                g.Count(),
                g.Average(r => (double)r.TotalScore)))
            .ToListAsync(ct);

        return rows.ToDictionary(x => x.TestId);
    }

    public async Task AddAsync(TestResult testResult, CancellationToken ct = default)
        => await _context.TestResults.AddAsync(testResult, ct);

    public void RemoveAnswers(IEnumerable<TestAnswer> answers)
        => _context.TestAnswers.RemoveRange(answers);
}
