using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class User : Entity
{
    private User(Id personId, Username username, string passwordHash, Id roleId)
    {
        PersonId = personId;
        Username = username;
        PasswordHash = passwordHash;
        RoleId = roleId;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private User()
    {
    } // For EF Core

    public Id PersonId { get; private set; } = default!;
    public Username Username { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public Id RoleId { get; private set; } = default!;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Person Person { get; private set; } = default!;
    public Role Role { get; private set; } = default!;
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];

    public static Result<User> Create(
        Id personId,
        Username username,
        string passwordHash,
        Id roleId)
    {
        var result = Validate(passwordHash);

        if (result.IsFailure)
            return Result.Failure<User>(result.Error);

        return new User(personId, username, passwordHash, roleId);
    }

    public Result Update(
        Username username,
        string passwordHash,
        bool isActive)
    {
        var result = Validate(passwordHash);

        if (result.IsFailure)
            return Result.Failure(result.Error);

        Username = username;
        PasswordHash = passwordHash;
        IsActive = isActive;
        UpdatedAt = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    private static Result Validate(string? passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result.Failure(DomainErrors.Entities.User.Password.Empty);

        if (passwordHash.Length > Constants.PasswordHashMaxLength)
            return Result.Failure(DomainErrors.Entities.User.Password.TooLong);

        return Result.Success();
    }

    public static class Constants
    {
        public const int UsernameMinLength = Username.MinLength;
        public const int UsernameMaxLength = Username.MaxLength;
        public const int PasswordHashMaxLength = 500;
    }
}