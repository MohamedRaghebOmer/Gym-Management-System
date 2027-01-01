using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class Trainer : Entity
{
    private Trainer(
        Id personId,
        string? specialization,
        DateOnly hireDate,
        string? notes)
    {
        PersonId = personId;
        Specialization = specialization;
        HireDate = hireDate;
        IsActive = true;
        Notes = notes;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Trainer()
    {
    } // For EF Core

    public Id PersonId { get; private set; } = default!;
    public string? Specialization { get; private set; }
    public DateOnly HireDate { get; private set; }
    public bool IsActive { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Person Person { get; private set; } = null!;

    public ICollection<Member> Members { get; private set; } = [];
    public ICollection<WorkoutPlan> WorkoutPlans { get; private set; } = [];

    public static Result<Trainer> Create(
        Id personId,
        string? specialization,
        DateOnly hireDate,
        string? notes)
    {
        specialization = string.IsNullOrWhiteSpace(specialization)
            ? null
            : specialization.Trim();

        notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim();

        var result = Validate(specialization, notes, hireDate);

        if (result.IsFailure)
            return Result.Failure<Trainer>(result.Error);

        return new Trainer(personId, specialization, hireDate, notes);
    }

    public Result Update(
        string? specialization,
        bool isActive,
        string? notes)
    {
        specialization = string.IsNullOrWhiteSpace(specialization)
            ? null
            : specialization.Trim();

        notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : notes.Trim();

        var result = Validate(specialization, notes, null);

        if (result.IsFailure)
            return Result.Failure(result.Error);

        Specialization = specialization;
        IsActive = isActive;
        Notes = notes;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    private static Result Validate(
        string? specialization,
        string? notes,
        DateOnly? hireDate)
    {
        List<Error> errors = [];

        if (specialization is not null &&
            specialization.Length > Constants.SpecializationMaxLength)
            errors.Add(DomainErrors.Entities.Trainer.Specialization.TooLong);

        if (notes is not null &&
            notes.Length > Constants.NotesMaxLength)
            errors.Add(DomainErrors.Entities.Trainer.Notes.TooLong);

        if (hireDate.HasValue)
        {
            if (hireDate.Value == default)
                errors.Add(DomainErrors.Entities.Trainer.HireDate.Required);
            else if (hireDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
                errors.Add(DomainErrors.Entities.Trainer.HireDate.InTheFuture);
        }

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }

    public static class Constants
    {
        public const int SpecializationMaxLength = 150;
        public const int NotesMaxLength = 1000;
    }
}