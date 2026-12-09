using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class TestResultService : ITestResultService
{
    private readonly IUnitOfWork _unitOfWork;

    public TestResultService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> SaveTestResultAsync(TestResultDTO testResultDTO, CancellationToken ct = default)
    {
        var test = await _unitOfWork.Tests.GetWithQuestionsAndAnswersAsync(
            testResultDTO.TestId,
            activeOnly: false,
            asNoTracking: true,
            ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {testResultDTO.TestId}.");

        var grading = GradeAttempt(test, testResultDTO);

        var testResult = new TestResult
        {
            UserId = testResultDTO.UserId,
            TestId = testResultDTO.TestId,
            Mode = test.TestType == TestType.FullTest ? TestAttemptMode.FullTest : TestAttemptMode.LessonPractice,
            TotalQuestions = grading.TotalQuestions,
            CorrectCount = grading.CorrectCount,
            ListeningCorrect = grading.ListeningCorrect,
            ReadingCorrect = grading.ReadingCorrect,
            ListeningScore = grading.ListeningScore,
            ReadingScore = grading.ReadingScore,
            TotalScore = grading.TotalScore,
            IsPassed = grading.IsPassed,
            StartedAt = DateTime.UtcNow,
            SubmittedAt = testResultDTO.SubmittedAt == default ? DateTime.UtcNow : testResultDTO.SubmittedAt,
            TestAnswers = grading.TestAnswers
        };

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            await _unitOfWork.TestResults.AddAsync(testResult, ct);

            if (grading.IsPassed && test.TestType == TestType.LevelCheckpoint && test.LevelId.HasValue)
            {
                await UnlockNextLevelIfNeededAsync(testResultDTO.UserId, test.LevelId.Value, ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);

            return testResult.Id;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<TestResultDTO> GetTestResultByIdAsync(int testResultId, CancellationToken ct = default)
    {
        var testResult = await _unitOfWork.TestResults.GetByIdWithAnswersAsync(testResultId, ct)
            ?? throw new NotFoundException($"Không tìm thấy kết quả test với ID {testResultId}.");

        return testResult.ToResultDto();
    }

    public async Task<TestResultDTO> GetByUserAndTestAsync(int userId, int testId, CancellationToken ct = default)
    {
        var result = await _unitOfWork.TestResults.GetByUserAndTestAsync(userId, testId, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException("Không tìm thấy kết quả bài test của người dùng.");

        return result.ToResultDto();
    }

    public async Task UpdateTestResultAsync(TestResultDTO dto, CancellationToken ct = default)
    {
        var testResult = await _unitOfWork.TestResults.GetByUserAndTestAsync(
                dto.UserId,
                dto.TestId,
                asNoTracking: false,
                ct: ct)
            ?? throw new NotFoundException("Không tìm thấy kết quả bài test để cập nhật.");

        var test = await _unitOfWork.Tests.GetWithQuestionsAndAnswersAsync(
            dto.TestId,
            activeOnly: false,
            asNoTracking: true,
            ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy bài test với ID {dto.TestId}.");

        var grading = GradeAttempt(test, dto);

        testResult.TotalQuestions = grading.TotalQuestions;
        testResult.CorrectCount = grading.CorrectCount;
        testResult.ListeningCorrect = grading.ListeningCorrect;
        testResult.ReadingCorrect = grading.ReadingCorrect;
        testResult.ListeningScore = grading.ListeningScore;
        testResult.ReadingScore = grading.ReadingScore;
        testResult.TotalScore = grading.TotalScore;
        testResult.IsPassed = grading.IsPassed;
        testResult.SubmittedAt = dto.SubmittedAt == default ? DateTime.UtcNow : dto.SubmittedAt;

        if (testResult.TestAnswers.Count > 0)
        {
            _unitOfWork.TestResults.RemoveAnswers(testResult.TestAnswers.ToList());
        }

        foreach (var ans in grading.TestAnswers)
        {
            ans.TestResultId = testResult.Id;
        }
        testResult.TestAnswers = grading.TestAnswers;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task UnlockNextLevelIfNeededAsync(int userId, int currentLevelId, CancellationToken ct)
    {
        var currentUserLevel = await _unitOfWork.UserLevels.GetAsync(userId, currentLevelId, asNoTracking: false, ct: ct);
        if (currentUserLevel is not null)
        {
            currentUserLevel.Status = LevelProgressStatus.Completed;
            currentUserLevel.CompletedAt = DateTime.UtcNow;
        }

        var currentLevel = await _unitOfWork.Levels.GetByIdAsync(currentLevelId, asNoTracking: true, ct: ct);
        if (currentLevel is null)
            return;

        var courseLevels = await _unitOfWork.Levels.GetByCourseAsync(currentLevel.CourseId, ct);
        var nextLevel = courseLevels.FirstOrDefault(l => l.SortOrder > currentLevel.SortOrder);
        if (nextLevel is null)
            return;

        var existingNext = await _unitOfWork.UserLevels.GetAsync(userId, nextLevel.Id, asNoTracking: false, ct: ct);
        if (existingNext is null)
        {
            await _unitOfWork.UserLevels.AddAsync(new UserLevel
            {
                UserId = userId,
                LevelId = nextLevel.Id,
                Status = LevelProgressStatus.InProgress,
                UnlockedAt = DateTime.UtcNow
            }, ct);
        }
        else if (existingNext.Status == LevelProgressStatus.Locked)
        {
            existingNext.Status = LevelProgressStatus.InProgress;
            existingNext.UnlockedAt = DateTime.UtcNow;
        }
    }

    private static (
        int TotalQuestions,
        int CorrectCount,
        int ListeningCorrect,
        int ReadingCorrect,
        int ListeningScore,
        int ReadingScore,
        int TotalScore,
        bool IsPassed,
        List<TestAnswer> TestAnswers) GradeAttempt(Test test, TestResultDTO dto)
    {
        var questionSkillMap = new Dictionary<int, SkillType>();
        var questionTypeMap = new Dictionary<int, QuestionType>();
        var correctAnswerIdsByQuestion = new Dictionary<int, HashSet<int>>();
        var acceptedTextsByQuestion = new Dictionary<int, HashSet<string>>();

        foreach (var group in test.QuestionGroups)
        {
            foreach (var question in group.Questions)
            {
                questionSkillMap[question.Id] = group.Skill;
                questionTypeMap[question.Id] = question.QuestionType;
                correctAnswerIdsByQuestion[question.Id] = question.Answers
                    .Where(a => a.IsCorrect)
                    .Select(a => a.Id)
                    .ToHashSet();

                if (question.QuestionType == QuestionType.FillInBlank)
                {
                    var accepted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var ans in question.Answers.Where(a => a.IsCorrect && !string.IsNullOrWhiteSpace(a.AnswerText)))
                    {
                        foreach (var variant in ans.AnswerText.Split('|', StringSplitOptions.RemoveEmptyEntries))
                        {
                            var normalized = NormalizeBlankAnswer(variant);
                            if (!string.IsNullOrEmpty(normalized))
                            {
                                accepted.Add(normalized);
                            }
                        }
                    }
                    acceptedTextsByQuestion[question.Id] = accepted;
                }
            }
        }

        int totalListening = questionSkillMap.Values.Count(s => s == SkillType.Listening);
        int totalReading = questionSkillMap.Values.Count(s => s != SkillType.Listening);

        int listeningCorrect = 0;
        int readingCorrect = 0;
        var answers = new List<TestAnswer>();

        foreach (var submitted in dto.Answers ?? new List<AnswerDTO>())
        {
            var isFillBlank = questionTypeMap.TryGetValue(submitted.QuestionId, out var qType)
                && qType == QuestionType.FillInBlank;

            bool isCorrect;
            int? selectedAnswerId = submitted.AnswerId;
            string? textAnswer = null;

            if (isFillBlank)
            {
                selectedAnswerId = null;
                textAnswer = string.IsNullOrWhiteSpace(submitted.TextAnswer) ? null : submitted.TextAnswer.Trim();
                var normalizedInput = NormalizeBlankAnswer(submitted.TextAnswer);
                isCorrect = !string.IsNullOrEmpty(normalizedInput)
                    && acceptedTextsByQuestion.TryGetValue(submitted.QuestionId, out var accepted)
                    && accepted.Contains(normalizedInput);
            }
            else
            {
                isCorrect = submitted.AnswerId.HasValue
                    && correctAnswerIdsByQuestion.TryGetValue(submitted.QuestionId, out var correctSet)
                    && correctSet.Contains(submitted.AnswerId.Value);
            }

            if (isCorrect && questionSkillMap.TryGetValue(submitted.QuestionId, out var skill))
            {
                if (skill == SkillType.Listening)
                    listeningCorrect++;
                else
                    readingCorrect++;
            }

            answers.Add(new TestAnswer
            {
                QuestionId = submitted.QuestionId,
                SelectedAnswerId = selectedAnswerId,
                TextAnswer = textAnswer,
                IsCorrect = isCorrect
            });
        }

        int totalQuestions = questionSkillMap.Count > 0 ? questionSkillMap.Count : answers.Count;
        int correctCount = listeningCorrect + readingCorrect;

        int listeningScore = ScaleToeicSkillScore(listeningCorrect, totalListening);
        int readingScore = ScaleToeicSkillScore(readingCorrect, totalReading);
        int totalScore = (totalListening + totalReading) > 0
            ? listeningScore + readingScore
            : (int)Math.Round(dto.Score);

        bool isPassed = test.PassScore.HasValue
            ? totalScore >= test.PassScore.Value
            : (totalQuestions > 0 && (double)correctCount / totalQuestions >= 0.6);

        return (totalQuestions, correctCount, listeningCorrect, readingCorrect, listeningScore, readingScore, totalScore, isPassed, answers);
    }

    private static string NormalizeBlankAnswer(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        return string.Join(' ', raw.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static int ScaleToeicSkillScore(int correct, int totalInSkill)
    {
        if (totalInSkill <= 0)
            return 0;

        double ratio = Math.Clamp((double)correct / totalInSkill, 0, 1);
        int raw = (int)Math.Round((5 + ratio * 490) / 5.0) * 5;
        return Math.Clamp(raw, 5, 495);
    }
}
