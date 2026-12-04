using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;

namespace FluentStep.BLL.Service;

public class LessonBundleService : ILessonBundleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public LessonBundleService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<int> CreateLessonBundleAsync(CreateLessonBundleDto dto, CancellationToken ct = default)
    {
        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            int maxSortLesson = await _unitOfWork.Lessons.GetMaxSortOrderByLevelAsync(dto.Level_Id, ct);

            var lesson = new Lesson
            {
                LevelId = dto.Level_Id,
                Title = dto.Title.Trim(),
                DayNumber = maxSortLesson + 1,
                SortOrder = maxSortLesson + 1
            };

            await _unitOfWork.Lessons.AddAsync(lesson, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            if (dto.Sections != null && dto.Sections.Count > 0)
            {
                var sections = dto.Sections.Select((s, index) => new Section
                {
                    LessonId = lesson.Id,
                    Title = s.Title.Trim(),
                    SectionType = string.IsNullOrWhiteSpace(s.Video_Url) ? SectionType.Theory : SectionType.Video,
                    VideoUrl = s.Video_Url,
                    TheoryContent = s.Theory_Content,
                    DurationSeconds = s.Duration,
                    SortOrder = index + 1
                }).ToList();

                await _unitOfWork.Sections.AddRangeAsync(sections, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }

            await _unitOfWork.CommitTransactionAsync(ct);
            await _cacheService.RemoveByPrefixAsync("courses:", ct);
            return lesson.Id;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
    }
}
