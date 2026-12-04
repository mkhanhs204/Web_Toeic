using FluentStep.DAL.Models.Common;
using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class Lesson : SoftDeletableEntity
{
    public int Id { get; set; }
    public int LevelId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DayNumber { get; set; } = 1;
    public SkillType Skill { get; set; } = SkillType.General;
    public int EstimatedMinutes { get; set; } = 30;
    public int SortOrder { get; set; }
    public bool IsFreePreview { get; set; } = true;

    public Level Level { get; set; } = null!;
    public ICollection<Section> Sections { get; set; } = new List<Section>();
    public ICollection<LessonVocabulary> Vocabularies { get; set; } = new List<LessonVocabulary>();
    public ICollection<Test> Tests { get; set; } = new List<Test>();
}
