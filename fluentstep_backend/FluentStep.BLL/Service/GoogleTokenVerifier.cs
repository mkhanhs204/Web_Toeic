using FluentStep.BLL.IService;
using FluentStep.BLL.Options;
using FluentStep.Shared.Exceptions;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace FluentStep.BLL.Service;

public class GoogleTokenVerifier : IGoogleTokenVerifier
{
    private readonly GoogleAuthOptions _options;

    public GoogleTokenVerifier(IOptions<GoogleAuthOptions> options)
    {
        _options = options.Value;
    }

    public async Task<GoogleUserPayload> VerifyIdTokenAsync(string idToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ClientId))
        {
            throw new BadRequestException("Google OAuth ClientId is not configured on the server.");
        }

        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _options.ClientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            return new GoogleUserPayload(
                payload.Subject,
                payload.Email,
                payload.Name ?? payload.Email,
                payload.Picture);
        }
        catch (InvalidJwtException)
        {
            throw new UnauthorizedException("Invalid or expired Google ID token.");
        }
    }
}
