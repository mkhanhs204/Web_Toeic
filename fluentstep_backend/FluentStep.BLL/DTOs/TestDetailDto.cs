namespace FluentStep.BLL.DTOs
{
    public class TestDetailDto
    {
        public int Id { get; set; }
        public int? Lesson_Id { get; set; }
        public int? Level_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? DocumentUrl { get; set; }
        public int TimeLimit { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalAttempts { get; set; }
        public double AverageScore { get; set; }
        public string ExamType { get; set; } = "Toeic";
        public string TestType { get; set; } = "LessonPractice";
        public int TotalQuestions { get; set; }
    }

    public class ToeicTestViewDto
    {
        public int Id { get; set; }
        public int? CourseId { get; set; }
        public int? LevelId { get; set; }
        public int? LessonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? DocumentUrl { get; set; }
        public string ExamType { get; set; } = "Toeic";
        public string TestType { get; set; } = string.Empty;
        public int TimeLimitMinutes { get; set; }
        public int TotalQuestions { get; set; }
        public int? PassScore { get; set; }
        public List<QuestionGroupDto> QuestionGroups { get; set; } = new();
    }

    public class QuestionGroupDto
    {
        public int Id { get; set; }
        public byte PartNumber { get; set; }
        public string Skill { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Directions { get; set; }
        public string? PassageContent { get; set; }
        public string? AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Transcript { get; set; }
        public int SortOrder { get; set; }
        public List<ToeicQuestionDto> Questions { get; set; } = new();
    }

    public class ToeicQuestionDto
    {
        public int Id { get; set; }
        public int QuestionNumber { get; set; }
        public string QuestionType { get; set; } = string.Empty;
        public string? QuestionText { get; set; }
        public string? AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Explanation { get; set; }
        public List<ToeicAnswerDto> Answers { get; set; } = new();
    }

    public class ToeicAnswerDto
    {
        public int Id { get; set; }
        public string OptionLabel { get; set; } = string.Empty;
        public string AnswerText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
