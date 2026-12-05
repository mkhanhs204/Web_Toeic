using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class SectionService : ISectionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public SectionService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<SectionResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var sections = await _unitOfWork.Sections.GetAllAsync(ct);
        return sections.Select(s => s.ToResponseDto()).ToList();
    }

    public async Task<SectionResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var section = await _unitOfWork.Sections.GetByIdAsync(id, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Section với ID {id}.");

        return section.ToResponseDto();
    }

    public async Task<SectionResponseDto> CreateAsync(SectionDto dto, CancellationToken ct = default)
    {
        var section = new Section
        {
            LessonId = dto.Lesson_Id,
            Title = dto.Title.Trim(),
            SectionType = string.IsNullOrWhiteSpace(dto.Video_Url) ? SectionType.Theory : SectionType.Video,
            VideoUrl = dto.Video_Url,
            DocumentUrl = string.IsNullOrWhiteSpace(dto.Document_Url) ? null : dto.Document_Url.Trim(),
            TheoryContent = dto.Theory_Content,
            SortOrder = dto.Sort_Order,
            DurationSeconds = dto.Duration
        };

        await _unitOfWork.Sections.AddAsync(section, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return section.ToResponseDto();
    }

    public async Task<SectionResponseDto> UpdateAsync(int id, SectionDto dto, CancellationToken ct = default)
    {
        var section = await _unitOfWork.Sections.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Section không tồn tại (ID {id}).");

        var sectionsInLesson = await _unitOfWork.Sections.GetOthersByLessonOrderedAsync(section.LessonId, id, ct);

        int maxOrder = sectionsInLesson.Count + 1;
        if (dto.Sort_Order < 1 || dto.Sort_Order > maxOrder)
        {
            throw new BadRequestException($"Sort_Order phải nằm trong khoảng từ 1 đến {maxOrder}.");
        }

        int oldOrder = section.SortOrder;
        int newOrder = dto.Sort_Order;

        if (newOrder < oldOrder)
        {
            foreach (var item in sectionsInLesson.Where(s => s.SortOrder >= newOrder && s.SortOrder < oldOrder))
                item.SortOrder++;
        }
        else if (newOrder > oldOrder)
        {
            foreach (var item in sectionsInLesson.Where(s => s.SortOrder <= newOrder && s.SortOrder > oldOrder))
                item.SortOrder--;
        }

        section.Title = dto.Title.Trim();
        section.VideoUrl = dto.Video_Url;
        section.DocumentUrl = string.IsNullOrWhiteSpace(dto.Document_Url) ? null : dto.Document_Url.Trim();
        section.TheoryContent = dto.Theory_Content;
        section.DurationSeconds = dto.Duration;
        section.SortOrder = newOrder;

        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return section.ToResponseDto();
    }

    public async Task<IEnumerable<SectionResponseDto>> GetByLessonAsync(int lessonId, CancellationToken ct = default)
    {
        var sections = await _unitOfWork.Sections.GetByLessonOrderedAsync(lessonId, ct);
        return sections.Select(s => s.ToResponseDto()).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var section = await _unitOfWork.Sections.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Section với ID {id}.");

        _unitOfWork.Sections.Remove(section);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
    }
}
