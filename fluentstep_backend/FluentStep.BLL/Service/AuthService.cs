using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FluentStep.BLL.IService;
using FluentStep.BLL.Options;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Exceptions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.BLL.Service;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;
    private readonly IGoogleTokenVerifier _googleTokenVerifier;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUnitOfWork unitOfWork,
        ICacheService cacheService,
        IGoogleTokenVerifier googleTokenVerifier,
        IOptions<JwtOptions> jwtOptions)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
        _googleTokenVerifier = googleTokenVerifier;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim();

        if (await _unitOfWork.Users.ExistsByEmailAsync(normalizedEmail, ct: ct))
        {
            throw new ConflictException("Email already exists");
        }

        var user = new User
        {
            FullName = request.Full_Name.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            AuthProvider = "Local",
            Role = Roles.Student
        };

        await _unitOfWork.Users.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return await IssueAuthTokensAsync(user, ct);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim();
        var user = await _unitOfWork.Users.GetByEmailAsync(normalizedEmail, ct);

        if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password");
        }

        return await IssueAuthTokensAsync(user, ct);
    }

    public async Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request, CancellationToken ct = default)
    {
        var payload = await _googleTokenVerifier.VerifyIdTokenAsync(request.IdToken, ct);

        var user = await _unitOfWork.Users.GetByGoogleIdAsync(payload.GoogleId, ct);

        if (user is null)
        {
            var existingByEmail = await _unitOfWork.Users.GetByEmailAsync(payload.Email, ct);
            if (existingByEmail is not null)
            {
                var trackedUser = await _unitOfWork.Users.GetByIdAsync(existingByEmail.Id, asNoTracking: false, ct: ct)
                    ?? existingByEmail;

                trackedUser.GoogleId = payload.GoogleId;
                trackedUser.AvatarUrl ??= payload.AvatarUrl;
                await _unitOfWork.SaveChangesAsync(ct);
                user = trackedUser;
            }
            else
            {
                user = new User
                {
                    FullName = payload.FullName,
                    Email = payload.Email,
                    PasswordHash = null,
                    GoogleId = payload.GoogleId,
                    AuthProvider = "Google",
                    AvatarUrl = payload.AvatarUrl,
                    Role = Roles.Student
                };

                await _unitOfWork.Users.AddAsync(user, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }

        return await IssueAuthTokensAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var tokenHash = HashToken(request.RefreshToken);
        var cacheKey = CacheKeys.RefreshToken(tokenHash);

        var userIdText = await _cacheService.GetStringAsync(cacheKey, ct);
        if (!int.TryParse(userIdText, out var userId))
        {
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        // Refresh Token Rotation: thu hồi ngay token cũ trước khi cấp cặp mới
        await _cacheService.RemoveAsync(cacheKey, ct);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, asNoTracking: true, ct: ct)
            ?? throw new UnauthorizedException("User no longer exists.");

        return await IssueAuthTokensAsync(user, ct);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return;

        var tokenHash = HashToken(request.RefreshToken);
        await _cacheService.RemoveAsync(CacheKeys.RefreshToken(tokenHash), ct);
    }

    private async Task<AuthResponse> IssueAuthTokensAsync(User user, CancellationToken ct)
    {
        var accessToken = GenerateJwtToken(user);
        var refreshToken = GenerateSecureRefreshToken();
        var refreshTokenHash = HashToken(refreshToken);

        await _cacheService.SetStringAsync(
            CacheKeys.RefreshToken(refreshTokenHash),
            user.Id.ToString(),
            TimeSpan.FromDays(_jwtOptions.RefreshTokenExpirationDays),
            ct);

        return new AuthResponse
        {
            Id = user.Id,
            Full_Name = user.FullName,
            Email = user.Email,
            Role = user.Role,
            AvatarUrl = user.AvatarUrl,
            Token = accessToken,
            RefreshToken = refreshToken
        };
    }

    private string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateSecureRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
