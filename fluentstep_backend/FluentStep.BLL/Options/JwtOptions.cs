using System.ComponentModel.DataAnnotations;

namespace FluentStep.BLL.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Key is required.")]
    [MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters long.")]
    public string Key { get; init; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Issuer is required.")]
    public string Issuer { get; init; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Audience is required.")]
    public string Audience { get; init; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Jwt:ExpireMinutes must be between 1 and 1440.")]
    public int ExpireMinutes { get; init; } = 60;

    [Range(1, 90, ErrorMessage = "Jwt:RefreshTokenExpirationDays must be between 1 and 90.")]
    public int RefreshTokenExpirationDays { get; init; } = 7;
}
