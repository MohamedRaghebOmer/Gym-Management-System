using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;

namespace GYM.Domain.Entities;

public sealed class Gym : Entity
{
    private Gym(string? name)
    {
        Name = name;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Gym()
    {
    } // For EF Core

    public string? Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public ICollection<Person> People { get; } = [];
    public ICollection<MembershipPlan> MembershipPlans { get; } = [];
    public ICollection<Exercise> Exercises { get; } = [];
    public ICollection<WorkoutPlan> WorkoutPlans { get; } = [];

    public static Result<Gym> Create(string? name)
    {
        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();

        var result = Validate(name);
        if (result.IsFailure)
            return Result.Failure<Gym>(result.Error);

        return new Gym(name);
    }

    public Result Update(string? name)
    {
        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();

        var result = Validate(name);
        if (result.IsFailure)
            return Result.Failure(result.Error);

        Name = name;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    private static Result Validate(string? name)
    {
        List<Error> errors = [];

        if (name is not null && name.Length < Constants.NameMinLength)
            errors.Add(DomainErrors.Entities.Gym.Name.TooShort);

        if (name is not null && name.Length > Constants.NameMaxLength)
            errors.Add(DomainErrors.Entities.Gym.Name.TooLong);

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }

    public static class Constants
    {
        public const int NameMinLength = 2;
        public const int NameMaxLength = 150;
    }
}