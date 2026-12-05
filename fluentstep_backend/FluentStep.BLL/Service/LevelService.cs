using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class LevelService : ILevelService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public LevelService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<LevelResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var cached = await _cacheService.GetAsync<List<LevelResponseDto>>(CacheKeys.LevelsAll, ct);
        if (cached is not null)
            return cached;

        var levels = await _unitOfWork.Levels.GetAllAsync(ct);
        var result = levels.Select(l => l.ToResponseDto()).ToList();

        await _cacheService.SetAsync(CacheKeys.LevelsAll, result, CacheTtl, ct);
        return result;
    }

    public async Task<LevelResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var level = await _unitOfWork.Levels.GetByIdAsync(id, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Level với ID {id}.");

        return level.ToResponseDto();
    }

    public async Task<LevelResponseDto> CreateAsync(LevelCreateDto dto, CancellationToken ct = default)
    {
        var maxSortOrder = await _unitOfWork.Levels.GetMaxSortOrderByCourseAsync(dto.Course_Id, ct);

        var level = new Level
        {
            CourseId = dto.Course_Id,
            Title = dto.Title.Trim(),
            Description = dto.Description,
            Difficulty = dto.Difficulty,
            TargetScore = dto.TargetScore > 0
                ? dto.TargetScore
                : (dto.Difficulty switch { 1 => 450, 2 => 650, _ => 850 }),
            SortOrder = maxSortOrder + 1,
            IsActive = true
        };

        await _unitOfWork.Levels.AddAsync(level, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await InvalidateLevelAndCourseCachesAsync(ct);

        return level.ToResponseDto();
    }

    public async Task<LevelResponseDto> UpdateAsync(int id, LevelUpdateDto dto, CancellationToken ct = default)
    {
        var level = await _unitOfWork.Levels.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Level với ID {id}.");

        var levelsInCourse = await _unitOfWork.Levels.GetOthersByCourseOrderedAsync(level.CourseId, id, ct);

        int maxSortOrder = levelsInCourse.Count + 1;
        if (dto.Sort_Order < 1 || dto.Sort_Order > maxSortOrder)
        {
            throw new BadRequestException($"Sort_Order phải nằm trong khoảng 1 đến {maxSortOrder}.");
        }

        int newSortOrder = dto.Sort_Order;
        if (newSortOrder < level.SortOrder)
        {
            foreach (var item in levelsInCourse.Where(l => l.SortOrder >= newSortOrder && l.SortOrder < level.SortOrder))
                item.SortOrder++;
        }
        else if (newSortOrder > level.SortOrder)
        {
            foreach (var item in levelsInCourse.Where(l => l.SortOrder <= newSortOrder && l.SortOrder > level.SortOrder))
                item.SortOrder--;
        }

        level.Title = dto.Title.Trim();
        level.Description = dto.Description;
        level.Difficulty = dto.Difficulty;
        if (dto.TargetScore > 0)
        {
            level.TargetScore = dto.TargetScore;
        }
        level.SortOrder = newSortOrder;

        await _unitOfWork.SaveChangesAsync(ct);
        await InvalidateLevelAndCourseCachesAsync(ct);

        return level.ToResponseDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var level = await _unitOfWork.Levels.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Level với ID {id}.");

        if (level.SortOrder <= 3)
        {
            throw new BadRequestException("Không thể ẩn Level mặc định (Sort_Order 1, 2, 3)!");
        }

        level.IsActive = false;
        await _unitOfWork.SaveChangesAsync(ct);
        await InvalidateLevelAndCourseCachesAsync(ct);
    }

    public async Task<IEnumerable<LevelResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct = default)
    {
        var cacheKey = CacheKeys.LevelsByCourse(courseId);
        var cached = await _cacheService.GetAsync<List<LevelResponseDto>>(cacheKey, ct);
        if (cached is not null)
            return cached;

        var levels = await _unitOfWork.Levels.GetByCourseAsync(courseId, ct);
        var result = levels.Select(l => l.ToResponseDto()).ToList();

        await _cacheService.SetAsync(cacheKey, result, CacheTtl, ct);
        return result;
    }

    public async Task RestoreAsync(int id, CancellationToken ct = default)
    {
        var level = await _unitOfWork.Levels.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Level với ID {id}.");

        level.IsActive = true;
        await _unitOfWork.SaveChangesAsync(ct);
        await InvalidateLevelAndCourseCachesAsync(ct);
    }

    private async Task InvalidateLevelAndCourseCachesAsync(CancellationToken ct)
    {
        await _cacheService.RemoveByPrefixAsync("levels:", ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
    }
}
