using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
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
        var parsedSkill = Enum.TryParse<SkillType>(dto.Skill, ignoreCase: true, out var skillVal)
            ? skillVal
            : SkillType.Grammar;

        var lesson = new Lesson
        {
            Title = dto.Title.Trim(),
            LevelId = dto.Level_Id,
            SortOrder = dto.Sort_Order,
            DayNumber = dto.DayNumber is > 0 ? dto.DayNumber.Value : (dto.Sort_Order > 0 ? dto.Sort_Order : 1),
            Skill = parsedSkill,
            EstimatedMinutes = dto.EstimatedMinutes is > 0 ? dto.EstimatedMinutes.Value : 25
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
        if (dto.DayNumber is > 0)
            lesson.DayNumber = dto.DayNumber.Value;
        if (!string.IsNullOrWhiteSpace(dto.Skill) && Enum.TryParse<SkillType>(dto.Skill, ignoreCase: true, out var parsedSkill))
            lesson.Skill = parsedSkill;
        if (dto.EstimatedMinutes is > 0)
            lesson.EstimatedMinutes = dto.EstimatedMinutes.Value;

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

    public async Task<LessonVocabularyDto> AddVocabularyAsync(int lessonId, LessonVocabularyUpsertDto dto, CancellationToken ct = default)
    {
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(lessonId, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy Lesson với ID {lessonId}.");

        if (string.IsNullOrWhiteSpace(dto.Word) || string.IsNullOrWhiteSpace(dto.MeaningVi))
            throw new BadRequestException("Từ vựng (Word) và Nghĩa tiếng Việt (MeaningVi) không được để trống.");

        var existing = await _unitOfWork.LessonVocabularies.GetByLessonAsync(lesson.Id, ct);
        var vocab = new LessonVocabulary
        {
            LessonId = lesson.Id,
            Word = dto.Word.Trim(),
            Phonetic = dto.Phonetic?.Trim(),
            PartOfSpeech = dto.PartOfSpeech?.Trim(),
            MeaningVi = dto.MeaningVi.Trim(),
            ExampleSentence = dto.ExampleSentence?.Trim(),
            AudioUrl = dto.AudioUrl?.Trim(),
            SortOrder = dto.SortOrder > 0 ? dto.SortOrder : existing.Count + 1
        };

        await _unitOfWork.LessonVocabularies.AddAsync(vocab, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return vocab.ToDto();
    }

    public async Task<LessonVocabularyDto> UpdateVocabularyAsync(int vocabId, LessonVocabularyUpsertDto dto, CancellationToken ct = default)
    {
        var vocab = await _unitOfWork.LessonVocabularies.GetByIdAsync(vocabId, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy từ vựng với ID {vocabId}.");

        if (string.IsNullOrWhiteSpace(dto.Word) || string.IsNullOrWhiteSpace(dto.MeaningVi))
            throw new BadRequestException("Từ vựng (Word) và Nghĩa tiếng Việt (MeaningVi) không được để trống.");

        vocab.Word = dto.Word.Trim();
        vocab.Phonetic = dto.Phonetic?.Trim();
        vocab.PartOfSpeech = dto.PartOfSpeech?.Trim();
        vocab.MeaningVi = dto.MeaningVi.Trim();
        vocab.ExampleSentence = dto.ExampleSentence?.Trim();
        vocab.AudioUrl = dto.AudioUrl?.Trim();
        if (dto.SortOrder > 0)
            vocab.SortOrder = dto.SortOrder;

        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);

        return vocab.ToDto();
    }

    public async Task DeleteVocabularyAsync(int vocabId, CancellationToken ct = default)
    {
        var vocab = await _unitOfWork.LessonVocabularies.GetByIdAsync(vocabId, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy từ vựng với ID {vocabId}.");

        _unitOfWork.LessonVocabularies.Remove(vocab);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("courses:", ct);
    }
}
