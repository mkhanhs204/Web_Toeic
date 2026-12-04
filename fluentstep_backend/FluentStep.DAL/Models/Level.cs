using FluentStep.DAL.Models.Common;

namespace FluentStep.DAL.Models;

public class Level : SoftDeletableEntity
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 1;
    public int TargetScore { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public Course Course { get; set; } = null!;
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<Test> Tests { get; set; } = new List<Test>();
    public ICollection<UserLevel> UserLevels { get; set; } = new List<UserLevel>();
}
