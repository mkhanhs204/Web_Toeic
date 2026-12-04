using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ILevelRepository
{
    Task<List<Level>> GetAllAsync(CancellationToken ct = default);
    Task<Level?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task<List<Level>> GetByCourseAsync(int courseId, CancellationToken ct = default);
    Task<int> GetMaxSortOrderByCourseAsync(int courseId, CancellationToken ct = default);
    Task<List<Level>> GetOthersByCourseOrderedAsync(int courseId, int excludeLevelId, CancellationToken ct = default);
    Task AddAsync(Level level, CancellationToken ct = default);
}
