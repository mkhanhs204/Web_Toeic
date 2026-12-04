using FluentStep.DAL.Models.Common;
using FluentStep.Shared.Constants;

namespace FluentStep.DAL.Models;

public class User : SoftDeletableEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public string? GoogleId { get; set; }
    public string AuthProvider { get; set; } = "Local";
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = Roles.Student;
    public int? TargetScore { get; set; }

    public ICollection<UserLevel> UserLevels { get; set; } = new List<UserLevel>();
    public ICollection<UserSectionProgress> SectionProgresses { get; set; } = new List<UserSectionProgress>();
    public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
}
