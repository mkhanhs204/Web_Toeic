using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class TestResult
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TestId { get; set; }
    public TestAttemptMode Mode { get; set; } = TestAttemptMode.FullTest;

    public int TotalQuestions { get; set; }
    public int CorrectCount { get; set; }
    public int ListeningCorrect { get; set; }
    public int ReadingCorrect { get; set; }
    public int ListeningScore { get; set; }
    public int ReadingScore { get; set; }
    public int TotalScore { get; set; }
    public int DurationSeconds { get; set; }
    public bool IsPassed { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Test Test { get; set; } = null!;
    public ICollection<TestAnswer> TestAnswers { get; set; } = new List<TestAnswer>();
}
