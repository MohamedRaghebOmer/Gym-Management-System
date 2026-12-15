using System.Reflection.Metadata;
using GYM.Application.DTOs.WorkoutPlan;
using GYM.Application.Errors;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace GYM.Application.Services;

public sealed class WorkoutPlanService : IWorkoutPlanService
{
    private readonly ILogger<WorkoutPlanService> _logger;
    private readonly IGymRepository _gymRepo;
    private readonly IWorkoutPlanRepository _repo;
    private readonly IMemberRepository _memberRepo;
    private readonly ITrainerRepository _trainerRepo;
    private readonly IUnitOfWork _unitOfwork;

    public WorkoutPlanService(
        IGymRepository gymRepo,
        IWorkoutPlanRepository repo,
        IMemberRepository memberRepo,
        ITrainerRepository trainerRepo,
        IUnitOfWork unitOfwork,
        ILogger<WorkoutPlanService> logger)
    {
        _gymRepo = gymRepo;
        _repo = repo;
        _memberRepo = memberRepo;
        _trainerRepo = trainerRepo;
        _unitOfwork = unitOfwork;
        _logger = logger;
    }


    public async Task<Result<int>> CreateAsync(
        int gymId,
        CreateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<Error> errors = [];

            var gymIdResult = Id.Create(gymId);
            if (gymIdResult.IsFailure)
                errors.Add(gymIdResult.Error);

            var memberIdResult = Id.Create(dto.MemberId);
            if (memberIdResult.IsFailure)
                errors.Add(memberIdResult.Error);

            var trainterIdResult = Id.Create(dto.TrainerId);
            if (trainterIdResult.IsFailure)
                errors.Add(trainterIdResult.Error);

            if (gymIdResult.IsSuccess)
            {
                var gymExists =
                    await _gymRepo.ExistsAsync(gymIdResult.Value, cancellationToken);

                if (!gymExists)
                    errors.Add(ServiceErrors.Gym.NotFound);
            }

            if (memberIdResult.IsSuccess)
            {
                var member =
                    await _memberRepo.GetByIdAsync(
                        memberIdResult.Value,
                        cancellationToken,
                        m => m.Person);

                if (member is null)
                    errors.Add(ServiceErrors.Member.NotFound);
                else if (member.Person.GymId != gymIdResult.Value)
                    errors.Add(ServiceErrors.WorkoutPlan.MemberGymMismatch);
            }

            if (trainterIdResult.IsSuccess)
            {
                var trainer =
                    await _trainerRepo.GetByIdAsync(
                        trainterIdResult.Value,
                        cancellationToken,
                        t => t.Person);

                if (trainer is null)
                    errors.Add(ServiceErrors.Trainer.NotFound);
                else if (trainer.Person.GymId != gymIdResult.Value)
                    errors.Add(ServiceErrors.WorkoutPlan.TrainerGymMismatch);
            }

            if (errors.Count > 0)
                return Result.Failure<int>(new ValidationErrors(errors.ToArray()));

            var workoutPlanResult = WorkoutPlan.Create(
                gymIdResult.Value,
                memberIdResult.Value,
                trainterIdResult.Value,
                dto.Name,
                dto.Description,
                dto.StartDate,
                dto.EndDate);

            if (workoutPlanResult.IsFailure)
            {
                if (workoutPlanResult.Error is ValidationErrors ve)
                    errors.AddRange(ve.Errors);
                else
                    errors.Add(workoutPlanResult.Error);
            }

            if (errors.Count > 0)
                return Result.Failure<int>(new ValidationErrors(errors.ToArray()));

            _repo.Add(workoutPlanResult.Value);
            await _unitOfwork.SaveChangesAsync(cancellationToken);

            return Result.Success(workoutPlanResult.Value.Id.Value);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while creating a workout plan.");
            return Result.Failure<int>(ServiceErrors.Common.Unexpected);
        }
    }

    public async Task<Result<WorkoutResponseDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var idResult = Id.Create(id);
            if (idResult.IsFailure)
                return Result.Failure<WorkoutResponseDto>(idResult.Error);

            var workoutPlan = await _repo.GetByIdAsync(idResult.Value, cancellationToken);
            if (workoutPlan is null)
                return Result.Failure<WorkoutResponseDto>(ServiceErrors.Common.NotFound);

            return WorkoutResponseDto.FromEntity(workoutPlan);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while retrieving a workout plan by ID.");
            return Result.Failure<WorkoutResponseDto>(ServiceErrors.Common.Unexpected);
        }
    }

    public async Task<Result<List<WorkoutResponseDto>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return (await _repo.GetAllAsync(cancellationToken))
                .Select(WorkoutResponseDto.FromEntity)
                .ToList();
        }
        catch (Exception e)
        {
            _logger.LogError(
                e,
                "An unexpected error occurred while retrieving all WorkoutPlan entities.");

            return Result.Failure<List<WorkoutResponseDto>>(ServiceErrors.Common.Unexpected);
        }
    }

    public async Task<Result<bool>> ExistsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var idResult = Id.Create(id);
            if (idResult.IsFailure)
                return Result.Failure<bool>(idResult.Error);

            return await _repo.ExistsAsync(idResult.Value, cancellationToken);
        }
        catch (Exception e)
        {
            _logger.LogError(
                e,
                "An unexpected error occurred while checking existence of a WorkoutPlan entity with ID {Id}.",
                id);
            return Result.Failure<bool>(ServiceErrors.Common.Unexpected);
        }
    }

    public async Task<Result> UpdateAsync(
        int id,
        UpdateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var idResult = Id.Create(id);
            if (idResult.IsFailure)
                return Result.Failure(idResult.Error);

            var workoutPlan = await _repo.GetByIdAsync(idResult.Value, cancellationToken);
            if (workoutPlan is null)
                return Result.Failure(ServiceErrors.Common.NotFound);

            var updateResult = workoutPlan.Update(
                dto.Name,
                dto.Description,
                dto.StartDate,
                dto.EndDate,
                dto.IsActive);

            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error);

            await _unitOfwork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while updating a workout plan.");
            return Result.Failure(ServiceErrors.Common.Unexpected);
        }
    }

    public async Task<Result> DeleteAsync(
        int id, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var idResult = Id.Create(id);
            if (idResult.IsFailure)
                return Result.Failure(idResult.Error);

            var deleted = 
                await _repo.RemoveAsync(idResult.Value, cancellationToken);

            if (!deleted)
                return Result.Failure(ServiceErrors.Common.NotFound);

            await _unitOfwork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while deleting a workout plan.");
            return Result.Failure(ServiceErrors.Common.Unexpected);
        }
    }
}