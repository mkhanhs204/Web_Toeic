namespace FluentStep.BLL.DTOs;

public class ProfileResponseDto
{
    public int Id { get; set; }
    public string Full_Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AuthProvider { get; set; } = "Local";
    public string? AvatarUrl { get; set; }
    public int? TargetScore { get; set; }
    public bool HasPassword { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileDto
{
    public string Full_Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public int? TargetScore { get; set; }
}

public class ChangePasswordDto
{
    public string? CurrentPassword { get; set; }
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
