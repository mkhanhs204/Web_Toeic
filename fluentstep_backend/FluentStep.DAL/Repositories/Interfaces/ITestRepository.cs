using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ITestRepository
{
    Task<List<Test>> GetAllActiveAsync(CancellationToken ct = default);
    Task<List<Test>> GetActiveByCourseAsync(int courseId, CancellationToken ct = default);
    Task<List<Test>> GetActiveByLessonAsync(int lessonId, CancellationToken ct = default);
    Task<List<Test>> GetActiveByLevelAsync(int levelId, CancellationToken ct = default);
    Task<Test?> GetByIdAsync(int id, bool activeOnly = true, bool asNoTracking = true, CancellationToken ct = default);
    Task<Test?> GetWithQuestionsAndAnswersAsync(int id, bool activeOnly = true, bool asNoTracking = true, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Test test, CancellationToken ct = default);
    void RemoveQuestionGroupsAndChildren(IEnumerable<QuestionGroup> groups);
}
