using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class QuestionGroup
{
    public int Id { get; set; }
    public int TestId { get; set; }
    public byte PartNumber { get; set; } = 5;
    public SkillType Skill { get; set; } = SkillType.Reading;
    public string? Title { get; set; }
    public string? Directions { get; set; }
    public string? PassageContent { get; set; }
    public string? AudioUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? Transcript { get; set; }
    public int SortOrder { get; set; } = 1;

    public Test Test { get; set; } = null!;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
