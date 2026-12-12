namespace GYM.Application.DTOs.Tokens;

public sealed record GeneratedRefreshToken(
    string Value,
    string TokenHash,
    DateTimeOffset ExpiresAtUtc
);