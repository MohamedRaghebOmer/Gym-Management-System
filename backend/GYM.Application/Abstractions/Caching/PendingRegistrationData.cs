namespace GYM.Application.Abstractions.Caching;

public sealed record PendingRegistrationData(
    Guid RegistrationId,
    string Email,
    string EmailHash,
    string VerificationTokenHash,
    string? RegistrationTokenHash = null,
    DateTimeOffset? RegistrationTokenExpiresAtUtc = null);

public enum PendingRegistrationCreationResult
{
    Created,
    EmailAlreadyPending
}
