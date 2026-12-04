using FluentStep.BLL.Validators;
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.UnitTests.Validators;

public class AuthValidatorsTests
{
    private readonly RegisterRequestValidator _registerValidator = new();
    private readonly LoginRequestValidator _loginValidator = new();
    private readonly GoogleLoginRequestValidator _googleValidator = new();
    private readonly RefreshTokenRequestValidator _refreshValidator = new();

    [Fact]
    public void RegisterValidator_ShouldPass_WhenAllFieldsAreValid()
    {
        var result = _registerValidator.Validate(new RegisterRequest
        {
            Full_Name = "Nguyen Van A",
            Email = "a@example.com",
            Password = "Password123"
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "a@example.com", "Password123")]
    [InlineData("Nguyen Van A", "invalid-email", "Password123")]
    [InlineData("Nguyen Van A", "a@example.com", "123")]
    public void RegisterValidator_ShouldFail_WhenInputIsInvalid(string name, string email, string password)
    {
        var result = _registerValidator.Validate(new RegisterRequest
        {
            Full_Name = name,
            Email = email,
            Password = password
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void LoginValidator_ShouldFail_WhenEmailOrPasswordInvalid()
    {
        var result = _loginValidator.Validate(new LoginRequest
        {
            Email = "not-an-email",
            Password = ""
        });

        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void GoogleAndRefreshValidators_ShouldFail_WhenTokensAreEmpty()
    {
        Assert.False(_googleValidator.Validate(new GoogleLoginRequest { IdToken = "" }).IsValid);
        Assert.False(_refreshValidator.Validate(new RefreshTokenRequest { RefreshToken = "   " }).IsValid);
    }
}
