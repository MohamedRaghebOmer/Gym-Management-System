using System.ComponentModel.DataAnnotations;

namespace GYM.Infrastructure.Authentication.JWT;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required] public string Issuer { get; init; } = null!;

    [Required] public string Audience { get; init; } = null!;

    [Range(1, 15)] public int AccessTokenMinutes { get; init; } = 5;

    [Range(1, 90)] public int RefreshTokenDays { get; init; } = 30;

    [Required] public string KeyId { get; init; } = null!;
}