using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class UserMappings
{
    public static UserResponseDto ToResponseDto(this User user) => new()
    {
        Id = user.Id,
        Full_Name = user.FullName,
        Email = user.Email,
        Role = user.Role,
        CreatedAt = user.CreatedAt
    };

    public static ProfileResponseDto ToProfileDto(this User user) => new()
    {
        Id = user.Id,
        Full_Name = user.FullName,
        Email = user.Email,
        Role = user.Role,
        AuthProvider = user.AuthProvider,
        AvatarUrl = user.AvatarUrl,
        TargetScore = user.TargetScore,
        HasPassword = !string.IsNullOrWhiteSpace(user.PasswordHash),
        CreatedAt = user.CreatedAt
    };
}
