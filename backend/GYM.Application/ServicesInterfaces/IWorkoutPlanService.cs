using GYM.Application.DTOs.WorkoutPlan;
using GYM.Domain.Shared;

namespace GYM.Application.ServicesInterfaces;

public interface IWorkoutPlanService
{
    Task<Result<int>> CreateAsync(
        int gymId,
        CreateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<WorkoutResponseDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<List<WorkoutResponseDto>>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        int id,
        UpdateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}