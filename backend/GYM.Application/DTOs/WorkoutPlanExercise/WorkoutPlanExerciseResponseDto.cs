using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.WorkoutPlanExercise;

public sealed record WorkoutPlanExerciseResponseDto(
    int Id,
    int WorkoutPlanId,
    int ExerciseId,
    byte Sets,
    byte? Reps,
    decimal? Weight,
    short? RestSeconds,
    byte DisplayOrder,
    string? Notes)
    : IResponseDto<Domain.Entities.WorkoutPlanExercise, WorkoutPlanExerciseResponseDto>
{
    public static WorkoutPlanExerciseResponseDto FromEntity(Domain.Entities.WorkoutPlanExercise entity)
    {
        return new WorkoutPlanExerciseResponseDto(
            entity.Id.Value,
            entity.WorkoutPlanId.Value,
            entity.ExerciseId.Value,
            entity.Sets,
            entity.Reps,
            entity.Weight,
            entity.RestSeconds,
            entity.DisplayOrder,
            entity.Notes);
    }
}