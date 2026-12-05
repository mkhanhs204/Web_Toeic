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

            var parsedSkill = Enum.TryParse<SkillType>(dto.Skill, ignoreCase: true, out var skillVal)
                ? skillVal
                : SkillType.Grammar;

            var lesson = new Lesson
            {
                LevelId = dto.Level_Id,
                Title = dto.Title.Trim(),
                DayNumber = dto.DayNumber is > 0 ? dto.DayNumber.Value : maxSortLesson + 1,
                Skill = parsedSkill,
                EstimatedMinutes = dto.EstimatedMinutes is > 0 ? dto.EstimatedMinutes.Value : 25,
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
                    DocumentUrl = string.IsNullOrWhiteSpace(s.Document_Url) ? null : s.Document_Url.Trim(),
                    TheoryContent = s.Theory_Content,
                    DurationSeconds = s.Duration,
                    SortOrder = index + 1
                }).ToList();

                await _unitOfWork.Sections.AddRangeAsync(sections, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }

            if (dto.Vocabularies != null && dto.Vocabularies.Count > 0)
            {
                var vocabs = dto.Vocabularies
                    .Where(v => !string.IsNullOrWhiteSpace(v.Word) && !string.IsNullOrWhiteSpace(v.MeaningVi))
                    .Select((v, index) => new LessonVocabulary
                    {
                        LessonId = lesson.Id,
                        Word = v.Word.Trim(),
                        Phonetic = v.Phonetic?.Trim(),
                        PartOfSpeech = v.PartOfSpeech?.Trim(),
                        MeaningVi = v.MeaningVi.Trim(),
                        ExampleSentence = v.ExampleSentence?.Trim(),
                        AudioUrl = v.AudioUrl?.Trim(),
                        SortOrder = v.SortOrder > 0 ? v.SortOrder : index + 1
                    }).ToList();

                if (vocabs.Count > 0)
                {
                    await _unitOfWork.LessonVocabularies.AddRangeAsync(vocabs, ct);
                    await _unitOfWork.SaveChangesAsync(ct);
                }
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
