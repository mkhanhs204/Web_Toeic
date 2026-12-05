using FluentStep.DAL.Models.Common;
using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class Section : SoftDeletableEntity
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SectionType SectionType { get; set; } = SectionType.Video;
    public string? VideoUrl { get; set; }
    public string? DocumentUrl { get; set; }
    public string? TheoryContent { get; set; }
    public int? PracticeTestId { get; set; }
    public int DurationSeconds { get; set; }
    public int SortOrder { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public Test? PracticeTest { get; set; }
    public ICollection<UserSectionProgress> UserProgresses { get; set; } = new List<UserSectionProgress>();
}
