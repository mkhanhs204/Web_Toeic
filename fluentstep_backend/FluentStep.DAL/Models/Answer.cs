namespace FluentStep.DAL.Models;

public class Answer
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string OptionLabel { get; set; } = "A";
    public string AnswerText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public Question Question { get; set; } = null!;
}
