using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class Question
{
    public int Id { get; set; }
    public int QuestionGroupId { get; set; }
    public int QuestionNumber { get; set; }
    public QuestionType QuestionType { get; set; } = QuestionType.SingleChoice;
    public string? QuestionText { get; set; }
    public string? AudioUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? Explanation { get; set; }

    public QuestionGroup QuestionGroup { get; set; } = null!;
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
