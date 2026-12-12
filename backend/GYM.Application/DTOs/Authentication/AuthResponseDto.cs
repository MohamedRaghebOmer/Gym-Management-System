namespace GYM.Application.DTOs.Authentication;

public sealed record AuthResponseDto(
    int UserId,
    string Username,
    string? Email,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc
);