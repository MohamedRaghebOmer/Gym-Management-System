using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.WorkoutPlan;

public sealed record WorkoutResponseDto(
    int Id,
    int MemberId,
    int TrainerId,
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt) : IResponseDto<Domain.Entities.WorkoutPlan, WorkoutResponseDto>
{
    public static WorkoutResponseDto FromEntity(Domain.Entities.WorkoutPlan entity)
    {
        return new WorkoutResponseDto(
            entity.Id.Value,
            entity.MemberId.Value,
            entity.TrainerId.Value,
            entity.Name,
            entity.Description,
            entity.StartDate,
            entity.EndDate,
            entity.IsActive,
            entity.CreatedAt,
            entity.UpdatedAt
        );
    }
}