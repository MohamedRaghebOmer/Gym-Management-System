using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GYM.Application.DTOs.Authentication;
using GYM.Application.Errors;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GYM.Infrastructure.Services.Auth;

public sealed class GoogleOAuthClient(
    HttpClient httpClient,
    IOptions<GoogleOAuthOptions> options,
    ILogger<GoogleOAuthClient> logger) : IGoogleOAuthClient
{
    private static readonly string[] ValidIssuers =
    [
        "https://accounts.google.com",
        "accounts.google.com"
    ];

    public async Task<Result<GoogleUserInfoDto>> ExchangeAuthorizationCodeAsync(
        string code,
        string redirectUri = "postmessage",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);

        var settings = options.Value;
        if (!settings.IsConfigured)
        {
            logger.LogError("Google OAuth is not configured (missing Google:ClientId or Google:ClientSecret).");
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.NotConfigured);
        }

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = settings.ClientId,
            ["client_secret"] = settings.ClientSecret,
            ["redirect_uri"] = string.IsNullOrWhiteSpace(redirectUri) ? "postmessage" : redirectUri.Trim(),
            ["grant_type"] = "authorization_code"
        });

        GoogleTokenResponse? tokenResponse;
        try
        {
            using var response = await httpClient.PostAsync(
                settings.TokenEndpoint,
                form,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Google OAuth token exchange failed with status {StatusCode}.",
                    (int)response.StatusCode);
                return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);
            }

            tokenResponse = await response.Content.ReadFromJsonAsync<GoogleTokenResponse>(
                cancellationToken: cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "Failed to communicate with Google OAuth token endpoint.");
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.ProviderUnavailable);
        }

        if (string.IsNullOrWhiteSpace(tokenResponse?.IdToken))
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);

        var payload = DecodeJwtPayload(tokenResponse.IdToken);
        if (payload is null)
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);

        if (!string.Equals(payload.Audience, settings.ClientId, StringComparison.Ordinal))
        {
            logger.LogWarning("Google ID token audience mismatch.");
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);
        }

        if (string.IsNullOrWhiteSpace(payload.Issuer) ||
            !ValidIssuers.Contains(payload.Issuer, StringComparer.Ordinal))
        {
            logger.LogWarning("Google ID token issuer is invalid.");
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);
        }

        var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (payload.ExpiresAtUnix <= nowUnix)
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode);

        if (payload.EmailVerified != true || string.IsNullOrWhiteSpace(payload.Email))
            return Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.EmailNotVerified);

        return Result.Success(new GoogleUserInfoDto(
            payload.Email.Trim(),
            EmailVerified: true,
            string.IsNullOrWhiteSpace(payload.Name) ? null : payload.Name.Trim()));
    }

    private static GoogleIdTokenPayload? DecodeJwtPayload(string idToken)
    {
        var parts = idToken.Split('.');
        if (parts.Length != 3)
            return null;

        try
        {
            var base64 = parts[1].Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2:
                    base64 += "==";
                    break;
                case 3:
                    base64 += "=";
                    break;
            }

            var jsonBytes = Convert.FromBase64String(base64);
            var json = Encoding.UTF8.GetString(jsonBytes);
            return JsonSerializer.Deserialize<GoogleIdTokenPayload>(json);
        }
        catch
        {
            return null;
        }
    }

    private sealed record GoogleTokenResponse(
        [property: JsonPropertyName("id_token")] string? IdToken);

    private sealed record GoogleIdTokenPayload(
        [property: JsonPropertyName("iss")] string? Issuer,
        [property: JsonPropertyName("aud")] string? Audience,
        [property: JsonPropertyName("exp")] long ExpiresAtUnix,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] bool? EmailVerified,
        [property: JsonPropertyName("name")] string? Name);
}
