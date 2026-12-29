using GYM.Domain.Enums;
using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class Person : Entity
{
    private Person(
        Id gymId,
        string fullName,
        Phone phone,
        Email? email,
        DateOfBirth dateOfBirth,
        Gender gender,
        string? address)
    {
        GymId = gymId;
        FullName = fullName;
        Phone = phone;
        Email = email;
        EmailVerified = email is null;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Address = address;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Person()
    {
    } // For EF Core

    public Id GymId { get; private set; } = default!;
    public string FullName { get; private set; } = null!;
    public Phone Phone { get; private set; } = default!;
    public Email? Email { get; private set; }
    public bool EmailVerified { get; private set; }
    public DateOfBirth DateOfBirth { get; private set; } = default!;
    public Gender Gender { get; private set; }
    public string? Address { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Gym? Gym { get; private set; }
    public Trainer? Trainer { get; private set; }
    public Member? Member { get; private set; }

    public static Result<Person> Create(
        Id gymId,
        string fullName,
        Phone phone,
        Email? email,
        DateOfBirth dateOfBirth,
        Gender gender,
        string? address)
    {
        fullName = string.IsNullOrWhiteSpace(fullName)
            ? string.Empty
            : fullName.Trim();

        address = string.IsNullOrWhiteSpace(address)
            ? null
            : address.Trim();

        var result = Validate(fullName, gender, address);

        if (result.IsFailure)
            return Result.Failure<Person>(result.Error);

        return new Person(
            gymId,
            fullName,
            phone,
            email,
            dateOfBirth,
            gender,
            address);
    }

    public Result Update(
        string fullName,
        Phone phone,
        Email? email,
        DateOfBirth dateOfBirth,
        Gender gender,
        string? address)
    {
        fullName = string.IsNullOrWhiteSpace(fullName)
            ? string.Empty
            : fullName.Trim();

        address = string.IsNullOrWhiteSpace(address)
            ? null
            : address.Trim();

        var result = Validate(fullName, gender, address);

        if (result.IsFailure)
            return Result.Failure(result.Error);

        FullName = fullName;
        Phone = phone;

        if (Email != email)
            EmailVerified = email is null;

        Email = email;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Address = address;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result VerifyEmail(DateTimeOffset now)
    {
        if (Email is null || EmailVerified)
        {
            return Result.Failure(
                DomainErrors.Entities.Person.EmailVerification.InvalidOrExpired);
        }

        EmailVerified = true;
        UpdatedAt = now.ToUniversalTime();

        return Result.Success();
    }

    public static Result Validate(
        string fullName,
        Gender gender,
        string? address)
    {
        List<Error> errors = [];

        // ====================== Full Name ======================

        if (string.IsNullOrWhiteSpace(fullName))
            errors.Add(DomainErrors.Entities.Person.FullName.Empty);

        else if (fullName.Length < Constants.FullNameMinLength)
            errors.Add(DomainErrors.Entities.Person.FullName.TooShort);

        if (fullName.Length > Constants.FullNameMaxLength)
            errors.Add(DomainErrors.Entities.Person.FullName.TooLong);

        // ====================== Gender ======================
        if (!Enum.IsDefined(typeof(Gender), gender))
            errors.Add(DomainErrors.Entities.Person.Gender.Invalid);

        // ====================== Address ======================

        if (address is not null && address.Length > Constants.AddressMaxLength)
            errors.Add(DomainErrors.Entities.Person.Address.TooLong);

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }

    public static class Constants
    {
        public const int FullNameMaxLength = 100;
        public const int FullNameMinLength = 2;

        public const int PhoneMaxLength = Phone.MaxLength;
        public const int PhoneMinLength = Phone.MinLength;

        public const int EmailMaxLength = Email.MaxLength;
        public const int MaxAge = DateOfBirth.MaxAge;

        public static readonly TimeSpan EmailVerificationTokenLifetime =
            TimeSpan.FromMinutes(30);

        public const int AddressMaxLength = 200;
    }
}