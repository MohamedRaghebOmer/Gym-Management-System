namespace GYM.Application.DTOs.Authentication;

public sealed record AuthResultDto(
    AuthResponseDto Response,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    bool RememberMe
);