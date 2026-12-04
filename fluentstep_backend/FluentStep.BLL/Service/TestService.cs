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

public class TestService : ITestService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);
    private static readonly string[] OptionLabels = ["A", "B", "C", "D", "E", "F"];

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public TestService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<TestDetailDto> UploadTestAsync(
        TestUploadDto testUploadDto,
        int courseId,
        int levelId,
        int lessonId,
        CancellationToken ct = default)
    {
        var questions = testUploadDto.Questions.Select((questionDto, qIndex) => new Question
        {
            QuestionNumber = qIndex + 1,
            QuestionType = QuestionType.SingleChoice,
            QuestionText = questionDto.QuestionText,
            Answers = questionDto.Answers.Select((answerDto, aIndex) => new Answer
            {
                OptionLabel = aIndex < OptionLabels.Length ? OptionLabels[aIndex] : (aIndex + 1).ToString(),
                AnswerText = answerDto.AnswerText,
                IsCorrect = answerDto.IsCorrect
            }).ToList()
        }).ToList();

        var test = new Test
        {
            CourseId = courseId > 0 ? courseId : null,
            LevelId = levelId > 0 ? levelId : null,
            LessonId = lessonId > 0 ? lessonId : null,
            Title = testUploadDto.Title.Trim(),
            Description = testUploadDto.Description,
            ExamType = ExamType.Toeic,
            TestType = lessonId > 0 ? TestType.LessonPractice : TestType.LevelCheckpoint,
            TimeLimitMinutes = testUploadDto.TimeLimit,
            TotalQuestions = questions.Count,
            IsPublished = true,
            QuestionGroups = new List<QuestionGroup>
            {
                new()
                {
                    PartNumber = 5,
                    Skill = SkillType.Reading,
                    Title = testUploadDto.Title.Trim(),
                    SortOrder = 1,
                    Questions = questions
                }
            }
        };

        await _unitOfWork.Tests.AddAsync(test, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("tests:", ct);

        return test.ToDetailDto();
    }

    public async Task<List<TestDetailDto>> GetAllAsync(CancellationToken ct = default)
    {
        var cached = await _cacheService.GetAsync<List<TestDetailDto>>(CacheKeys.TestsAll, ct);
        if (cached is not null)
            return cached;

        var tests = await _unitOfWork.Tests.GetAllActiveAsync(ct);
        var result = await MapTestsWithStatsAsync(tests, ct);

        await _cacheService.SetAsync(CacheKeys.TestsAll, result, CacheTtl, ct);
        return result;
    }

    public async Task<List<TestDetailDto>> GetByCourseAsync(int courseId, CancellationToken ct = default)
    {
        var tests = await _unitOfWork.Tests.GetActiveByCourseAsync(courseId, ct);
        return await MapTestsWithStatsAsync(tests, ct);
    }

    public async Task<TestDetailDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var cacheKey = CacheKeys.TestDetail(id);
        var cached = await _cacheService.GetAsync<TestDetailDto>(cacheKey, ct);
        if (cached is not null)
            return cached;

        var test = await _unitOfWork.Tests.GetByIdAsync(id, activeOnly: true, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {id}.");

        var statsMap = await _unitOfWork.TestResults.GetAttemptStatsByTestIdsAsync(new[] { id }, ct);
        statsMap.TryGetValue(id, out var stats);
        var result = test.ToDetailDto(stats);

        await _cacheService.SetAsync(cacheKey, result, CacheTtl, ct);
        return result;
    }

    public async Task<TestUploadDto> GetDetailsForEditAsync(int id, CancellationToken ct = default)
    {
        var test = await _unitOfWork.Tests.GetWithQuestionsAndAnswersAsync(
                id,
                activeOnly: false,
                asNoTracking: true,
                ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {id}.");

        return test.ToUploadDto();
    }

    public async Task<ToeicTestViewDto> GetToeicViewAsync(int id, CancellationToken ct = default)
    {
        var cacheKey = CacheKeys.ToeicTestView(id);
        var cached = await _cacheService.GetAsync<ToeicTestViewDto>(cacheKey, ct);
        if (cached is not null)
            return cached;

        var test = await _unitOfWork.Tests.GetWithQuestionsAndAnswersAsync(
                id,
                activeOnly: true,
                asNoTracking: true,
                ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {id}.");

        var result = test.ToToeicViewDto();
        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(15), ct);
        return result;
    }

    public async Task<List<TestDetailDto>> GetByLessonAsync(int lessonId, CancellationToken ct = default)
    {
        var tests = await _unitOfWork.Tests.GetActiveByLessonAsync(lessonId, ct);
        return await MapTestsWithStatsAsync(tests, ct);
    }

    public async Task<List<TestDetailDto>> GetByLevelAsync(int levelId, CancellationToken ct = default)
    {
        var tests = await _unitOfWork.Tests.GetActiveByLevelAsync(levelId, ct);
        return await MapTestsWithStatsAsync(tests, ct);
    }

    public async Task<TestDetailDto> UpdateAsync(int id, TestUploadDto dto, CancellationToken ct = default)
    {
        var test = await _unitOfWork.Tests.GetWithQuestionsAndAnswersAsync(
                id,
                activeOnly: true,
                asNoTracking: false,
                ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {id}.");

        test.LessonId = dto.Lesson_Id > 0 ? dto.Lesson_Id : null;
        test.LevelId = dto.Level_Id > 0 ? dto.Level_Id : null;
        test.Title = dto.Title.Trim();
        test.Description = dto.Description;
        test.TimeLimitMinutes = dto.TimeLimit;
        test.TotalQuestions = dto.Questions.Count;

        if (test.QuestionGroups.Count > 0)
        {
            _unitOfWork.Tests.RemoveQuestionGroupsAndChildren(test.QuestionGroups);
        }

        test.QuestionGroups = new List<QuestionGroup>
        {
            new()
            {
                PartNumber = 5,
                Skill = SkillType.Reading,
                Title = test.Title,
                SortOrder = 1,
                Questions = dto.Questions.Select((q, qIndex) => new Question
                {
                    QuestionNumber = qIndex + 1,
                    QuestionType = QuestionType.SingleChoice,
                    QuestionText = q.QuestionText,
                    Answers = q.Answers.Select((a, aIndex) => new Answer
                    {
                        OptionLabel = aIndex < OptionLabels.Length ? OptionLabels[aIndex] : (aIndex + 1).ToString(),
                        AnswerText = a.AnswerText,
                        IsCorrect = a.IsCorrect
                    }).ToList()
                }).ToList()
            }
        };

        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("tests:", ct);

        var statsMap = await _unitOfWork.TestResults.GetAttemptStatsByTestIdsAsync(new[] { id }, ct);
        statsMap.TryGetValue(id, out var stats);
        return test.ToDetailDto(stats);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var test = await _unitOfWork.Tests.GetByIdAsync(id, activeOnly: false, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {id}.");

        test.IsPublished = false;
        await _unitOfWork.SaveChangesAsync(ct);
        await _cacheService.RemoveByPrefixAsync("tests:", ct);
    }

    private async Task<List<TestDetailDto>> MapTestsWithStatsAsync(List<Test> tests, CancellationToken ct)
    {
        if (tests.Count == 0)
            return new List<TestDetailDto>();

        var statsMap = await _unitOfWork.TestResults.GetAttemptStatsByTestIdsAsync(
            tests.Select(t => t.Id),
            ct);

        return tests.Select(t =>
        {
            statsMap.TryGetValue(t.Id, out var stats);
            return t.ToDetailDto(stats);
        }).ToList();
    }
}
