using GYM.Application.Abstractions;

namespace GYM.Application.DTOs.Trainer;

public sealed record TrainerResponseDto(
    int Id,
    int PersonId,
    string? Specialization,
    DateTimeOffset HireDate,
    bool IsActive,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.Trainer, TrainerResponseDto>
{
    public static TrainerResponseDto FromEntity(Domain.Entities.Trainer entity)
    {
        return new TrainerResponseDto(
            entity.Id.Value,
            entity.PersonId.Value,
            entity.Specialization,
            entity.HireDate,
            entity.IsActive,
            entity.Notes,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}