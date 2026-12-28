using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.RefreshToken;

public sealed record RefreshTokenResponseDto(
    int Id,
    int UserId,
    string TokenHash,
    string? ReplacedByTokenHash,
    DateTimeOffset ExpiresAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset? RevokedAt)
    : IResponseDto<Domain.Entities.RefreshToken, RefreshTokenResponseDto>
{
    public static RefreshTokenResponseDto FromEntity(Domain.Entities.RefreshToken entity)
    {
        return new RefreshTokenResponseDto(
            entity.Id.Value,
            entity.UserId.Value,
            entity.TokenHash,
            entity.ReplacedByTokenHash,
            entity.ExpiresAt,
            entity.CreatedAt,
            entity.RevokedAt);
    }
}