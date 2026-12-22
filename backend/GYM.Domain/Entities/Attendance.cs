using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class Attendance : Entity
{
    private Attendance(
        Id memberId,
        DateTimeOffset checkIn,
        DateTimeOffset? checkOut)
    {
        MemberId = memberId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Attendance()
    {
    } // For EF Core

    public Id MemberId { get; private set; } = default!;
    public DateTimeOffset CheckIn { get; private set; }
    public DateTimeOffset? CheckOut { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }

    public Member? Member { get; private set; }

    public static Result<Attendance> Create(
        Id memberId,
        DateTimeOffset checkIn,
        DateTimeOffset? checkOut)
    {
        checkIn = checkIn.ToUniversalTime();
        checkOut = checkOut?.ToUniversalTime();

        var result = Validate(checkIn, checkOut);
        if (result.IsFailure)
            return Result.Failure<Attendance>(result.Error);

        return new Attendance(memberId, checkIn, checkOut);
    }

    public Result Update(
        DateTimeOffset checkIn,
        DateTimeOffset? checkOut)
    {
        checkIn = checkIn.ToUniversalTime();
        checkOut = checkOut?.ToUniversalTime();

        var result = Validate(checkIn, checkOut);
        if (result.IsFailure)
            return Result.Failure(result.Error);

        CheckIn = checkIn;
        CheckOut = checkOut;

        return Result.Success();
    }

    private static Result Validate(
        DateTimeOffset checkIn,
        DateTimeOffset? checkOut)
    {
        List<Error> errors = [];

        if (checkIn == default)
            errors.Add(DomainErrors.Entities.Attendance.CheckIn.Required);

        if (checkOut.HasValue && checkIn != default && checkOut.Value <= checkIn)
            errors.Add(DomainErrors.Entities.Attendance.CheckOut.MustBeGreaterThanCheckIn);

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }
}