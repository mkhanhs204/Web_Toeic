namespace FluentStep.DAL.Models;

public class UserSectionProgress
{
    public int UserId { get; set; }
    public int SectionId { get; set; }
    public bool IsCompleted { get; set; }
    public decimal ProgressPercent { get; set; }
    public int PlaybackPositionSeconds { get; set; }
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public User User { get; set; } = null!;
    public Section Section { get; set; } = null!;
}
