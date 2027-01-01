using System.Text.RegularExpressions;
using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;

namespace GYM.Domain.ValueObjects;

public sealed record Username : ValueObject
{
    public const int MinLength = 3;
    public const int MaxLength = 30;

    private Username(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    public static Result<Username> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return Result.Failure<Username>(DomainErrors.ValueObjects.Username.Empty);

        value = value.Trim();

        if (value.Length < MinLength) return Result.Failure<Username>(DomainErrors.ValueObjects.Username.TooShort);

        if (value.Length > MaxLength) return Result.Failure<Username>(DomainErrors.ValueObjects.Username.TooLong);

        // Only allow characters, letters, numbers, and underscores.
        if (!Regex.IsMatch(value, @"^[a-zA-Z0-9_]+$"))
            return Result.Failure<Username>(DomainErrors.ValueObjects.Username.InvalidFormat);

        return new Username(value);
    }

    /// <summary>
    ///     Creates an Username object from a database value without validation.
    ///     This method must be only used when retrieving the value from the database, as it bypasses the validation logic.
    /// </summary>
    /// <param name="value">
    ///     The value to create the object from.
    /// </param>
    /// <returns>
    ///     The created object.
    /// </returns>
    public static Username FromDatabase(string value)
    {
        return new Username(value);
    }
}