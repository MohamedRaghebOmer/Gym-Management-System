namespace GYM.Application.DTOs.Tokens;

public sealed record GeneratedAccessToken(
    string Value,
    DateTimeOffset ExpiresAtUtc
);