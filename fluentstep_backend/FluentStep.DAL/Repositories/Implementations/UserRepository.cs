using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly FsaDbContext _context;

    public UserRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
        => await _context.Users.AsNoTracking().ToListAsync(ct);

    public async Task<User?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.Users.AsNoTracking() : _context.Users.AsQueryable();
        return await query.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User?> GetByGoogleIdAsync(string googleId, CancellationToken ct = default)
        => await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.GoogleId == googleId, ct);

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeUserId = null, CancellationToken ct = default)
        => await _context.Users.AnyAsync(
            u => u.Email == email && (!excludeUserId.HasValue || u.Id != excludeUserId.Value),
            ct);

    public async Task<int> CountNonAdminUsersAsync(CancellationToken ct = default)
        => await _context.Users.CountAsync(u => u.Role != Roles.Admin, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
        => await _context.Users.AddAsync(user, ct);

    public void Remove(User user)
        => _context.Users.Remove(user);
}
