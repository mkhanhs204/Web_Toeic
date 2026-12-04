namespace FluentStep.BLL.IService;

public sealed record GoogleUserPayload(
    string GoogleId,
    string Email,
    string FullName,
    string? AvatarUrl);

public interface IGoogleTokenVerifier
{
    Task<GoogleUserPayload> VerifyIdTokenAsync(string idToken, CancellationToken ct = default);
}
