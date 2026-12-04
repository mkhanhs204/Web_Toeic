using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public sealed record TestAttemptStats(int TestId, int TotalAttempts, double AverageScore);

public interface ITestResultRepository
{
    Task<TestResult?> GetByIdWithAnswersAsync(int testResultId, CancellationToken ct = default);
    Task<TestResult?> GetByUserAndTestAsync(int userId, int testId, bool asNoTracking = true, CancellationToken ct = default);
    Task<List<TestResult>> GetHistoryByUserAsync(int userId, int take = 20, CancellationToken ct = default);
    Task<Dictionary<int, TestAttemptStats>> GetAttemptStatsByTestIdsAsync(IEnumerable<int> testIds, CancellationToken ct = default);
    Task AddAsync(TestResult testResult, CancellationToken ct = default);
    void RemoveAnswers(IEnumerable<TestAnswer> answers);
}
