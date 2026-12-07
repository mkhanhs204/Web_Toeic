using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class TestUploadDto
    {
        public string Title { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? DocumentUrl { get; set; }
        public List<QuestionDto> Questions { get; set; } = new();
        public int? Lesson_Id { get; set; }
        public int Level_Id { get; set; }
        public int TimeLimit { get; set; }

    }

    public class QuestionDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<AnswerDto> Answers { get; set; } = new();
    }

    public class AnswerDto
    {
        public int Id { get; set; }
        public string AnswerText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }

    public class ToeicTestUpsertDto
    {
        public int? CourseId { get; set; }
        public int? LevelId { get; set; }
        public int? LessonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? DocumentUrl { get; set; }
        public string ExamType { get; set; } = "Toeic";
        public string TestType { get; set; } = "LessonPractice";
        public int TimeLimitMinutes { get; set; } = 15;
        public int? PassScore { get; set; }
        public bool IsPublished { get; set; } = true;
        public List<QuestionGroupUpsertDto> QuestionGroups { get; set; } = new();
    }

    public class QuestionGroupUpsertDto
    {
        public byte PartNumber { get; set; } = 5;
        public string? Skill { get; set; }
        public string? Title { get; set; }
        public string? Directions { get; set; }
        public string? PassageContent { get; set; }
        public string? AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Transcript { get; set; }
        public int SortOrder { get; set; } = 1;
        public List<ToeicQuestionUpsertDto> Questions { get; set; } = new();
    }

    public class ToeicQuestionUpsertDto
    {
        public int QuestionNumber { get; set; }
        public string QuestionType { get; set; } = "SingleChoice";
        public string? QuestionText { get; set; }
        public string? AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Explanation { get; set; }
        public List<ToeicAnswerUpsertDto> Answers { get; set; } = new();
    }

    public class ToeicAnswerUpsertDto
    {
        public string? OptionLabel { get; set; }
        public string AnswerText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
