using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;

namespace GYM.Domain.ValueObjects;

public sealed record Money : ValueObject
{
    private Money(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; private set; }

    public static Result<Money> Create(decimal value)
    {
        if (value <= 0)
            return Result.Failure<Money>(DomainErrors.ValueObjects.Money.LessThanOrEqualToZero);

        return new Money(value);
    }

    public static Money FromDatabase(decimal value)
    {
        return new Money(value);
    }
}