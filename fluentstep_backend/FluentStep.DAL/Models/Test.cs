using FluentStep.DAL.Models.Common;
using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class Test : SoftDeletableEntity
{
    public int Id { get; set; }
    public int? CourseId { get; set; }
    public int? LevelId { get; set; }
    public int? LessonId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? DocumentUrl { get; set; }
    public ExamType ExamType { get; set; } = ExamType.Toeic;
    public TestType TestType { get; set; } = TestType.LessonPractice;
    public int TimeLimitMinutes { get; set; }
    public int TotalQuestions { get; set; }
    public int? PassScore { get; set; }
    public bool IsPublished { get; set; } = true;

    public Course? Course { get; set; }
    public Level? Level { get; set; }
    public Lesson? Lesson { get; set; }
    public ICollection<QuestionGroup> QuestionGroups { get; set; } = new List<QuestionGroup>();
    public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
}
