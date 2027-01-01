namespace GYM.Application.Abstractions.Caching;

public interface IPendingRegistrationStore
{
    Task<PendingRegistrationCreationResult> TryCreateAsync(
        PendingRegistrationData registration,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    Task<PendingRegistrationData?> GetByIdAsync(
        Guid registrationId,
        CancellationToken cancellationToken = default);

    Task<PendingRegistrationData?> GetByEmailHashAsync(
        string emailHash,
        CancellationToken cancellationToken = default);

    Task<bool> TryAcquireLockAsync(
        Guid registrationId,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        PendingRegistrationData registration,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    Task<bool> CompleteAsync(
        PendingRegistrationData registration,
        string lockId,
        CancellationToken cancellationToken = default);

    Task<bool> ReleaseLockAsync(
        Guid registrationId,
        string lockId,
        CancellationToken cancellationToken = default);
}
