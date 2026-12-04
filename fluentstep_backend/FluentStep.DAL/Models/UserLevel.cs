using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Models;

public class UserLevel
{
    public int UserId { get; set; }
    public int LevelId { get; set; }
    public LevelProgressStatus Status { get; set; } = LevelProgressStatus.InProgress;
    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public User User { get; set; } = null!;
    public Level Level { get; set; } = null!;
}
