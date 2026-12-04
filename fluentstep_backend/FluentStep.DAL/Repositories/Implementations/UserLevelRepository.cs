using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Repositories.Implementations;

public class UserLevelRepository : IUserLevelRepository
{
    private readonly FsaDbContext _context;

    public UserLevelRepository(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserLevel>> GetByUserAsync(int userId, CancellationToken ct = default)
        => await _context.UserLevels
            .AsNoTracking()
            .Where(ul => ul.UserId == userId)
            .ToListAsync(ct);

    public async Task<UserLevel?> GetAsync(int userId, int levelId, bool asNoTracking = true, CancellationToken ct = default)
    {
        var query = asNoTracking ? _context.UserLevels.AsNoTracking() : _context.UserLevels.AsQueryable();
        return await query.FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LevelId == levelId, ct);
    }

    public async Task AddAsync(UserLevel userLevel, CancellationToken ct = default)
        => await _context.UserLevels.AddAsync(userLevel, ct);
}
