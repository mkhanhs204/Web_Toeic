using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface IUserLevelRepository
{
    Task<List<UserLevel>> GetByUserAsync(int userId, CancellationToken ct = default);
    Task<UserLevel?> GetAsync(int userId, int levelId, bool asNoTracking = true, CancellationToken ct = default);
    Task AddAsync(UserLevel userLevel, CancellationToken ct = default);
}
