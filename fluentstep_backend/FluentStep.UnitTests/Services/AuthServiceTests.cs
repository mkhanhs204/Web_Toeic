using FluentStep.BLL.IService;
using FluentStep.BLL.Options;
using FluentStep.BLL.Service;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Exceptions;
using Microsoft.Extensions.Options;
using Moq;
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IUserRepository> _usersMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly Mock<IGoogleTokenVerifier> _googleVerifierMock = new();
    private readonly IOptions<JwtOptions> _jwtOptions;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _uowMock.Setup(u => u.Users).Returns(_usersMock.Object);
        _jwtOptions = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Key = "UnitTest_SuperSecret_JwtKey_Minimum_32_Bytes_Long!",
            Issuer = "FluentStep.Tests",
            Audience = "FluentStep.Tests.Client",
            ExpireMinutes = 60,
            RefreshTokenExpirationDays = 7
        });

        _sut = new AuthService(
            _uowMock.Object,
            _cacheMock.Object,
            _googleVerifierMock.Object,
            _jwtOptions);
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateStudentAndStoreHashedRefreshToken_WhenEmailIsUnique()
    {
        var request = new RegisterRequest
        {
            Full_Name = "  Nguyen Van A ",
            Email = "  student@example.com  ",
            Password = "Password123!"
        };

        _usersMock.Setup(r => r.ExistsByEmailAsync("student@example.com", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        User? capturedUser = null;
        _usersMock.Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) =>
            {
                u.Id = 42;
                capturedUser = u;
            })
            .Returns(Task.CompletedTask);

        string? capturedCacheKey = null;
        string? capturedCacheVal = null;
        TimeSpan? capturedExpiry = null;
        _cacheMock.Setup(c => c.SetStringAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, TimeSpan, CancellationToken>((k, v, e, _) =>
            {
                capturedCacheKey = k;
                capturedCacheVal = v;
                capturedExpiry = e;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.RegisterAsync(request);

        Assert.NotNull(capturedUser);
        Assert.Equal("Nguyen Van A", capturedUser!.FullName);
        Assert.Equal("student@example.com", capturedUser.Email);
        Assert.Equal(Roles.Student, capturedUser.Role);
        Assert.Equal("Local", capturedUser.AuthProvider);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", capturedUser.PasswordHash));

        Assert.Equal(42, result.Id);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));

        Assert.NotNull(capturedCacheKey);
        Assert.StartsWith("rt:", capturedCacheKey!);
        Assert.DoesNotContain(result.RefreshToken!, capturedCacheKey!); // SHA-256 hashed, not raw token
        Assert.Equal("42", capturedCacheVal);
        Assert.Equal(TimeSpan.FromDays(7), capturedExpiry);

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrowConflictException_WhenEmailAlreadyExists()
    {
        _usersMock.Setup(r => r.ExistsByEmailAsync("dup@example.com", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.RegisterAsync(new RegisterRequest
        {
            Full_Name = "User",
            Email = "dup@example.com",
            Password = "Password123!"
        }));

        _usersMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnJwtAndRefreshToken_WhenCredentialsAreValid()
    {
        var user = new User
        {
            Id = 7,
            FullName = "Admin User",
            Email = "admin@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = Roles.Admin
        };

        _usersMock.Setup(r => r.GetByEmailAsync("admin@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "admin@example.com",
            Password = "admin123"
        });

        Assert.Equal(7, result.Id);
        Assert.Equal(Roles.Admin, result.Role);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorizedException_WhenPasswordDoesNotMatch()
    {
        var user = new User
        {
            Id = 7,
            Email = "user@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct-password"),
            Role = Roles.Student
        };

        _usersMock.Setup(r => r.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedException>(() => _sut.LoginAsync(new LoginRequest
        {
            Email = "user@example.com",
            Password = "wrong-password"
        }));
    }

    [Fact]
    public async Task GoogleLoginAsync_ShouldCreateNewGoogleUser_WhenAccountDoesNotExist()
    {
        var payload = new GoogleUserPayload("google-sub-123", "newgoogle@example.com", "Google Learner", "https://pic.test/a.png");

        _googleVerifierMock.Setup(v => v.VerifyIdTokenAsync("valid-id-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(payload);
        _usersMock.Setup(r => r.GetByGoogleIdAsync("google-sub-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _usersMock.Setup(r => r.GetByEmailAsync("newgoogle@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        User? createdUser = null;
        _usersMock.Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) =>
            {
                u.Id = 99;
                createdUser = u;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.GoogleLoginAsync(new GoogleLoginRequest { IdToken = "valid-id-token" });

        Assert.NotNull(createdUser);
        Assert.Equal("Google", createdUser!.AuthProvider);
        Assert.Equal("google-sub-123", createdUser.GoogleId);
        Assert.Null(createdUser.PasswordHash);
        Assert.Equal("https://pic.test/a.png", result.AvatarUrl);
        Assert.Equal(99, result.Id);
    }

    [Fact]
    public async Task GoogleLoginAsync_ShouldLinkGoogleId_WhenLocalUserMatchesEmail()
    {
        var existingUser = new User
        {
            Id = 15,
            FullName = "Local User",
            Email = "local@example.com",
            PasswordHash = "hashed",
            AuthProvider = "Local",
            Role = Roles.Student
        };
        var payload = new GoogleUserPayload("google-sub-999", "local@example.com", "Local User", "https://pic.test/avatar.png");

        _googleVerifierMock.Setup(v => v.VerifyIdTokenAsync("valid-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(payload);
        _usersMock.Setup(r => r.GetByGoogleIdAsync("google-sub-999", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _usersMock.Setup(r => r.GetByEmailAsync("local@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);
        _usersMock.Setup(r => r.GetByIdAsync(15, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        var result = await _sut.GoogleLoginAsync(new GoogleLoginRequest { IdToken = "valid-token" });

        Assert.Equal("google-sub-999", existingUser.GoogleId);
        Assert.Equal("https://pic.test/avatar.png", existingUser.AvatarUrl);
        Assert.Equal(15, result.Id);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldRotateTokenAndIssueNewPair_WhenTokenExistsInRedis()
    {
        const string oldToken = "raw-refresh-token-value";
        var user = new User
        {
            Id = 5,
            FullName = "Student Five",
            Email = "five@example.com",
            Role = Roles.Student
        };

        _cacheMock.Setup(c => c.GetStringAsync(It.Is<string>(k => k.StartsWith("rt:")), It.IsAny<CancellationToken>()))
            .ReturnsAsync("5");
        _usersMock.Setup(r => r.GetByIdAsync(5, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await _sut.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = oldToken });

        Assert.Equal(5, result.Id);
        Assert.NotEqual(oldToken, result.RefreshToken);
        _cacheMock.Verify(c => c.RemoveAsync(It.Is<string>(k => k.StartsWith("rt:")), It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.SetStringAsync(It.Is<string>(k => k.StartsWith("rt:")), "5", TimeSpan.FromDays(7), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldThrowUnauthorizedException_WhenTokenExpiredOrRevoked()
    {
        _cacheMock.Setup(c => c.GetStringAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _sut.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = "revoked-token" }));

        _cacheMock.Verify(c => c.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LogoutAsync_ShouldRemoveHashedRefreshTokenKey_WhenTokenProvided()
    {
        await _sut.LogoutAsync(new LogoutRequest { RefreshToken = "some-refresh-token" });

        _cacheMock.Verify(
            c => c.RemoveAsync(It.Is<string>(k => k.StartsWith("rt:")), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
