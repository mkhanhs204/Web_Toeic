namespace FluentStep.DAL.Models;

public class TestAnswer
{
    public int Id { get; set; }
    public int TestResultId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedAnswerId { get; set; }
    public string? TextAnswer { get; set; }
    public bool IsCorrect { get; set; }
    public bool IsFlagged { get; set; }

    public TestResult TestResult { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Answer? SelectedAnswer { get; set; }
}
