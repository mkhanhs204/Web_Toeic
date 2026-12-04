using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class LessonService : ILessonService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public LessonService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<LessonResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var lessons = await _unitOfWork.Lessons.GetAllAsync(ct);
        return lessons.Select(l => l.ToResponseDto()).ToList();
    }

    public async Task<LessonResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(id, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Lesson với ID {id}.");

        return lesson.ToResponseDto();
    }

    public async Task<LessonResponseDto> CreateAsync(LessonDtos dto, CancellationToken ct = default)
    {
        var lesson = new Lesson
        {
            Title = dto.Title.Trim(),
            LevelId = dto.Level_Id,
            SortOrder = dto.Sort_Order,
            DayNumber = dto.Sort_Order > 0 ? dto.Sort_Order : 1
        };

        await _unitOfWork.Lessons.AddAsync(lesson, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return lesson.ToResponseDto();
    }

    public async Task<LessonResponseDto> UpdateAsync(int id, LessonDtos dto, CancellationToken ct = default)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Lesson với ID {id}.");

        var lessonsInLevel = await _unitOfWork.Lessons.GetOthersByLevelOrderedAsync(dto.Level_Id, id, ct);

        int maxSortOrder = lessonsInLevel.Count + 1;
        if (dto.Sort_Order < 1 || dto.Sort_Order > maxSortOrder)
        {
            throw new BadRequestException($"Sort_Order phải nằm trong khoảng 1 đến {maxSortOrder}.");
        }

        int newSortOrder = dto.Sort_Order;
        if (lesson.SortOrder > 0)
        {
            if (newSortOrder < lesson.SortOrder)
            {
                foreach (var item in lessonsInLevel.Where(l => l.SortOrder >= newSortOrder && l.SortOrder < lesson.SortOrder))
                    item.SortOrder++;
            }
            else if (newSortOrder > lesson.SortOrder)
            {
                foreach (var item in lessonsInLevel.Where(l => l.SortOrder <= newSortOrder && l.SortOrder > lesson.SortOrder))
                    item.SortOrder--;
            }
        }
        else
        {
            foreach (var item in lessonsInLevel.Where(l => l.SortOrder >= newSortOrder))
                item.SortOrder++;
        }

        lesson.Title = dto.Title.Trim();
        lesson.LevelId = dto.Level_Id;
        lesson.SortOrder = newSortOrder;

        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return lesson.ToResponseDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Lesson với ID {id}.");

        _unitOfWork.Lessons.Remove(lesson);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
    }

    public async Task<IEnumerable<LessonResponseDto>> GetByLevelAsync(int levelId, CancellationToken ct = default)
    {
        var lessons = await _unitOfWork.Lessons.GetByLevelAsync(levelId, ct);
        return lessons.Select(l => l.ToResponseDto()).ToList();
    }

    public async Task<IEnumerable<LessonVocabularyDto>> GetVocabulariesAsync(int lessonId, CancellationToken ct = default)
    {
        var items = await _unitOfWork.LessonVocabularies.GetByLessonAsync(lessonId, ct);
        return items.Select(v => v.ToDto()).ToList();
    }
}
