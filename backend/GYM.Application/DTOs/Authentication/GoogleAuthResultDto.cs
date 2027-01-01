namespace GYM.Application.DTOs.Authentication;

public sealed record GoogleAuthResponseDto(
    string Status,
    AuthResponseDto? Auth,
    string? RegistrationToken,
    string? Email)
{
    public const string AuthenticatedStatus = "authenticated";
    public const string RegistrationRequiredStatus = "registration_required";
}

public sealed record GoogleAuthResultDto(
    GoogleAuthResponseDto Response,
    string? RefreshToken = null,
    DateTimeOffset? RefreshTokenExpiresAtUtc = null,
    bool RememberMe = false);
