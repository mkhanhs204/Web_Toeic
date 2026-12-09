using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;

namespace FluentStep.BLL.Mappings;

public static class TestMappings
{
    public static TestDetailDto ToDetailDto(this Test test, TestAttemptStats? stats = null) => new()
    {
        Id = test.Id,
        Lesson_Id = test.LessonId,
        Level_Id = test.LevelId,
        Title = test.Title,
        Description = test.Description,
        DocumentUrl = test.DocumentUrl,
        TimeLimit = test.TimeLimitMinutes,
        IsActive = test.IsPublished,
        CreatedAt = test.CreatedAt,
        TotalAttempts = stats?.TotalAttempts ?? 0,
        AverageScore = stats?.AverageScore ?? 0,
        ExamType = test.ExamType.ToString(),
        TestType = test.TestType.ToString(),
        TotalQuestions = test.TotalQuestions
    };

    public static TestUploadDto ToUploadDto(this Test test)
    {
        var questions = test.QuestionGroups
            .OrderBy(g => g.PartNumber)
            .ThenBy(g => g.SortOrder)
            .SelectMany(g => g.Questions.OrderBy(q => q.QuestionNumber))
            .Select(q => new QuestionDto
            {
                Id = q.Id,
                QuestionText = q.QuestionText ?? string.Empty,
                Answers = q.Answers.Select(a => new AnswerDto
                {
                    Id = a.Id,
                    AnswerText = a.AnswerText,
                    IsCorrect = a.IsCorrect
                }).ToList()
            })
            .ToList();

        return new TestUploadDto
        {
            Title = test.Title,
            TimeLimit = test.TimeLimitMinutes,
            Description = test.Description ?? string.Empty,
            Level_Id = test.LevelId ?? 0,
            Lesson_Id = test.LessonId,
            Questions = questions
        };
    }

    public static ToeicTestViewDto ToToeicViewDto(this Test test) => new()
    {
        Id = test.Id,
        CourseId = test.CourseId,
        LevelId = test.LevelId,
        LessonId = test.LessonId,
        Title = test.Title,
        Description = test.Description,
        DocumentUrl = test.DocumentUrl,
        ExamType = test.ExamType.ToString(),
        TestType = test.TestType.ToString(),
        TimeLimitMinutes = test.TimeLimitMinutes,
        TotalQuestions = test.TotalQuestions,
        PassScore = test.PassScore,
        QuestionGroups = test.QuestionGroups
            .OrderBy(g => g.PartNumber)
            .ThenBy(g => g.SortOrder)
            .Select(g => new QuestionGroupDto
            {
                Id = g.Id,
                PartNumber = g.PartNumber,
                Skill = g.Skill.ToString(),
                Title = g.Title,
                Directions = g.Directions,
                PassageContent = g.PassageContent,
                AudioUrl = g.AudioUrl,
                ImageUrl = g.ImageUrl,
                Transcript = g.Transcript,
                SortOrder = g.SortOrder,
                Questions = g.Questions
                    .OrderBy(q => q.QuestionNumber)
                    .Select(q => new ToeicQuestionDto
                    {
                        Id = q.Id,
                        QuestionNumber = q.QuestionNumber,
                        QuestionType = q.QuestionType.ToString(),
                        QuestionText = q.QuestionText,
                        AudioUrl = q.AudioUrl,
                        ImageUrl = q.ImageUrl,
                        Explanation = q.Explanation,
                        Answers = q.Answers
                            .OrderBy(a => a.OptionLabel)
                            .Select(a => new ToeicAnswerDto
                            {
                                Id = a.Id,
                                OptionLabel = a.OptionLabel,
                                AnswerText = a.AnswerText,
                                IsCorrect = a.IsCorrect
                            })
                            .ToList()
                    })
                    .ToList()
            })
            .ToList()
    };

    public static TestResultDTO ToResultDto(this TestResult result) => new()
    {
        UserId = result.UserId,
        TestId = result.TestId,
        Score = result.TotalScore,
        SubmittedAt = result.SubmittedAt,
        TotalQuestions = result.TotalQuestions,
        CorrectCount = result.CorrectCount,
        ListeningCorrect = result.ListeningCorrect,
        ReadingCorrect = result.ReadingCorrect,
        ListeningScore = result.ListeningScore,
        ReadingScore = result.ReadingScore,
        TotalScore = result.TotalScore,
        IsPassed = result.IsPassed,
        Answers = result.TestAnswers?.Select(ta => new AnswerDTO
        {
            QuestionId = ta.QuestionId,
            AnswerId = ta.SelectedAnswerId,
            TextAnswer = ta.TextAnswer
        }).ToList() ?? new()
    };
}
