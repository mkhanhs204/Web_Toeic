using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync(CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByGoogleIdAsync(string googleId, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, int? excludeUserId = null, CancellationToken ct = default);
    Task<int> CountNonAdminUsersAsync(CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    void Remove(User user);
}
