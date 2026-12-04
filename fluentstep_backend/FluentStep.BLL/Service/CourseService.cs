using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class CourseService : ICourseService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public CourseService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<CourseResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var cached = await _cacheService.GetAsync<List<CourseResponseDto>>(CacheKeys.CoursesAll, ct);
        if (cached is not null)
            return cached;

        var courses = await _unitOfWork.Courses.GetAllAsync(ct);
        var result = courses.Select(c => c.ToResponseDto()).ToList();

        await _cacheService.SetAsync(CacheKeys.CoursesAll, result, CacheTtl, ct);
        return result;
    }

    public async Task<CourseResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy course với ID {id}.");

        return course.ToResponseDto();
    }

    public async Task<CourseDetailsDto> GetCourseDetailsAsync(int id, CancellationToken ct = default)
    {
        var cacheKey = CacheKeys.CourseDetail(id);
        var cached = await _cacheService.GetAsync<CourseDetailsDto>(cacheKey, ct);
        if (cached is not null)
            return cached;

        var course = await _unitOfWork.Courses.GetWithDetailsAsync(id, ct)
            ?? throw new NotFoundException($"Không tìm thấy course với ID {id}.");

        var result = course.ToDetailsDto();
        await _cacheService.SetAsync(cacheKey, result, CacheTtl, ct);
        return result;
    }

    public async Task<CourseDetailsDto> GetFirstCourseDetailsAsync(CancellationToken ct = default)
    {
        var cached = await _cacheService.GetAsync<CourseDetailsDto>(CacheKeys.FirstCourseDetails, ct);
        if (cached is not null)
            return cached;

        var course = await _unitOfWork.Courses.GetFirstWithDetailsAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy course nào trong database.");

        var result = course.ToDetailsDto();
        await _cacheService.SetAsync(CacheKeys.FirstCourseDetails, result, CacheTtl, ct);
        return result;
    }

    public async Task<CourseResponseDto> CreateAsync(CourseDTOs dto, CancellationToken ct = default)
    {
        var title = dto.Title.Trim();
        var course = new Course
        {
            Title = title,
            Slug = GenerateSlug(title),
            Description = dto.Description,
            ThumbnailUrl = dto.Thumbnail,
            ExamType = ExamType.Toeic,
            IsPublished = true
        };

        await _unitOfWork.Courses.AddAsync(course, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return course.ToResponseDto();
    }

    public async Task<CourseResponseDto> UpdateAsync(int id, CourseDTOs dto, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy course với ID {id}.");

        course.Title = dto.Title.Trim();
        course.Description = dto.Description;
        course.ThumbnailUrl = dto.Thumbnail;

        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return course.ToResponseDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy course với ID {id}.");

        _unitOfWork.Courses.Remove(course);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
    }

    private static string GenerateSlug(string title)
    {
        var baseSlug = new string(title
            .ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-')
            .ToArray())
            .Trim('-');

        while (baseSlug.Contains("--"))
            baseSlug = baseSlug.Replace("--", "-");

        return $"{(string.IsNullOrEmpty(baseSlug) ? "course" : baseSlug)}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
    }
}
