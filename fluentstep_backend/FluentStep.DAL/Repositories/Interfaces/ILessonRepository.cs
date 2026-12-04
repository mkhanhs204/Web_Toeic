using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ILessonRepository
{
    Task<List<Lesson>> GetAllAsync(CancellationToken ct = default);
    Task<Lesson?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task<Lesson?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<List<Lesson>> GetByLevelAsync(int levelId, CancellationToken ct = default);
    Task<int> GetMaxSortOrderByLevelAsync(int levelId, CancellationToken ct = default);
    Task<List<Lesson>> GetOthersByLevelOrderedAsync(int levelId, int excludeLessonId, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Lesson lesson, CancellationToken ct = default);
    void Remove(Lesson lesson);
}
