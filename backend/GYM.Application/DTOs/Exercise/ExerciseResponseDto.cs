using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Exercise;

public sealed record ExerciseResponseDto(
    int Id,
    int GymId,
    string Name,
    string MuscleGroup,
    string? Description,
    string? Instructions,
    string? VideoUrl,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.Exercise, ExerciseResponseDto>
{
    public static ExerciseResponseDto FromEntity(Domain.Entities.Exercise entity)
    {
        return new ExerciseResponseDto(
            entity.Id.Value,
            entity.GymId.Value,
            entity.Name,
            entity.MuscleGroup,
            entity.Description,
            entity.Instructions,
            entity.VideoUrl,
            entity.IsActive,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}