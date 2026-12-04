using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ISectionRepository
{
    Task<List<Section>> GetAllAsync(CancellationToken ct = default);
    Task<Section?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task<List<Section>> GetByLessonOrderedAsync(int lessonId, CancellationToken ct = default);
    Task<List<Section>> GetOthersByLessonOrderedAsync(int lessonId, int excludeSectionId, CancellationToken ct = default);
    Task<int> CountByCourseAsync(int courseId, CancellationToken ct = default);
    Task AddAsync(Section section, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Section> sections, CancellationToken ct = default);
    void Remove(Section section);
}
