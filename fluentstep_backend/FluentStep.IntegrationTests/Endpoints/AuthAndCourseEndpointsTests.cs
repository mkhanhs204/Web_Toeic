using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentStep.IntegrationTests.Infrastructure;
using FluentStep.Shared.Common;
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.IntegrationTests.Endpoints;

public class AuthAndCourseEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _client;

    public AuthAndCourseEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RegisterRefreshAndLogout_ShouldCompleteFullTokenLifecycle()
    {
        var email = $"learner_{Guid.NewGuid():N}@fluentstep.test";

        // 1. Register
        var registerRes = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Full_Name = "Integration Learner",
            Email = email,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.OK, registerRes.StatusCode);

        var registerPayload = await registerRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);
        Assert.NotNull(registerPayload);
        Assert.True(registerPayload!.Success);
        Assert.NotNull(registerPayload.Data);
        Assert.False(string.IsNullOrWhiteSpace(registerPayload.Data!.Token));
        Assert.False(string.IsNullOrWhiteSpace(registerPayload.Data.RefreshToken));

        var rt1 = registerPayload.Data.RefreshToken!;

        // 2. Refresh -> rotates token
        var refreshRes = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest
        {
            RefreshToken = rt1
        });
        Assert.Equal(HttpStatusCode.OK, refreshRes.StatusCode);

        var refreshPayload = await refreshRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);
        var rt2 = refreshPayload!.Data!.RefreshToken!;
        Assert.NotEqual(rt1, rt2);

        // 3. Reusing old token rt1 must return 401
        var reuseRes = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest
        {
            RefreshToken = rt1
        });
        Assert.Equal(HttpStatusCode.Unauthorized, reuseRes.StatusCode);

        // 4. Logout revokes rt2
        var logoutRes = await _client.PostAsJsonAsync("/api/auth/logout", new LogoutRequest
        {
            RefreshToken = rt2
        });
        Assert.Equal(HttpStatusCode.OK, logoutRes.StatusCode);

        // 5. Refresh after logout must return 401
        var afterLogoutRes = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest
        {
            RefreshToken = rt2
        });
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogoutRes.StatusCode);
    }

    [Fact]
    public async Task GoogleLogin_ShouldReturnTokens_WhenValidIdTokenProvided()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/google", new GoogleLoginRequest
        {
            IdToken = "valid-google-token"
        });

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);
        Assert.True(payload!.Success);
        Assert.Equal("google.user@fluentstep.test", payload.Data!.Email);
        Assert.False(string.IsNullOrWhiteSpace(payload.Data.RefreshToken));
    }

    [Fact]
    public async Task GoogleLogin_ShouldReturn401ApiResponse_WhenInvalidIdTokenProvided()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/google", new GoogleLoginRequest
        {
            IdToken = "bad-token"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<object>>(JsonOptions);
        Assert.NotNull(payload);
        Assert.False(payload!.Success);
    }

    [Fact]
    public async Task Register_ShouldReturn400ValidationError_WhenPayloadInvalid()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Full_Name = "",
            Email = "not-email",
            Password = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<object>>(JsonOptions);
        Assert.NotNull(payload);
        Assert.False(payload!.Success);
        Assert.NotNull(payload.Errors);
        Assert.True(payload.Errors!.Count >= 3);
    }

    [Fact]
    public async Task GetCourseDetails_ShouldReturnSeededCourse_AndReturn404WhenMissing()
    {
        var okRes = await _client.GetAsync("/api/course/1/details");
        Assert.Equal(HttpStatusCode.OK, okRes.StatusCode);

        var bodyText = await okRes.Content.ReadAsStringAsync();
        Assert.Contains("TOEIC Integration", bodyText);

        var notFoundRes = await _client.GetAsync("/api/course/9999/details");
        Assert.Equal(HttpStatusCode.NotFound, notFoundRes.StatusCode);
    }
}
