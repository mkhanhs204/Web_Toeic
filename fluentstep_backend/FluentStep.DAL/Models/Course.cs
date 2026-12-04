using FluentStep.DAL.Models.Common;
using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class Course : SoftDeletableEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public ExamType ExamType { get; set; } = ExamType.Toeic;
    public bool IsPublished { get; set; } = true;

    public ICollection<Level> Levels { get; set; } = new List<Level>();
    public ICollection<Test> Tests { get; set; } = new List<Test>();
}
