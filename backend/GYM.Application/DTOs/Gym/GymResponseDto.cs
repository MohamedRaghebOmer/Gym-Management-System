using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Gym;

public sealed record GymResponseDto(
    int Id,
    string? Name,
    DateTimeOffset CreatedAt)
    : IResponseDto<Domain.Entities.Gym, GymResponseDto>
{
    public static GymResponseDto FromEntity(Domain.Entities.Gym entity)
    {
        return new GymResponseDto(
            entity.Id.Value,
            entity.Name,
            entity.CreatedAt);
    }
}