using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class RefreshToken : Entity
{
    private RefreshToken(
        Id userId,
        string tokenHash,
        DateTimeOffset expiresAt,
        bool rememberMe)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        RememberMe = rememberMe;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private RefreshToken()
    {
    } // For EF Core

    public Id UserId { get; private set; } = default!;
    public string TokenHash { get; private set; } = null!;
    public string? ReplacedByTokenHash { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public bool RememberMe { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public Guid Version { get; private set; } = Guid.NewGuid();

    public User? User { get; private set; }

    public static Result<RefreshToken> Create(
        Id userId,
        string tokenHash,
        DateTimeOffset expiresAt,
        bool rememberMe = true)
    {
        tokenHash = string.IsNullOrWhiteSpace(tokenHash)
            ? string.Empty
            : tokenHash.Trim();

        expiresAt = expiresAt.ToUniversalTime();

        var result = Validate(tokenHash, expiresAt);

        if (result.IsFailure)
            return Result.Failure<RefreshToken>(result.Error);

        return new RefreshToken(userId, tokenHash, expiresAt, rememberMe);
    }

    public Result Revoke(string? replacedByTokenHash = null)
    {
        if (IsRevoked)
            return Result.Failure(DomainErrors.Entities.RefreshToken.AlreadyRevoked);

        replacedByTokenHash = string.IsNullOrWhiteSpace(replacedByTokenHash)
            ? null
            : replacedByTokenHash.Trim();

        if (replacedByTokenHash is not null &&
            replacedByTokenHash.Length > Constants.ReplacedByTokenHashMaxLength)
            return Result.Failure(
                DomainErrors.Entities.RefreshToken.TokenHash.TooLong);

        IsRevoked = true;
        RevokedAt = DateTimeOffset.UtcNow;
        ReplacedByTokenHash = replacedByTokenHash;

        Version = Guid.NewGuid();

        return Result.Success();
    }

    private static Result Validate(
        string tokenHash,
        DateTimeOffset expiresAt)
    {
        List<Error> errors = [];

        if (string.IsNullOrWhiteSpace(tokenHash))
            errors.Add(DomainErrors.Entities.RefreshToken.TokenHash.Empty);

        else if (tokenHash.Length > Constants.TokenHashMaxLength)
            errors.Add(DomainErrors.Entities.RefreshToken.TokenHash.TooLong);

        if (expiresAt == default)
            errors.Add(DomainErrors.Entities.RefreshToken.ExpiresAt.Required);

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }

    public static class Constants
    {
        public const int TokenHashMaxLength = 64;
        public const int ReplacedByTokenHashMaxLength = TokenHashMaxLength;
    }
}