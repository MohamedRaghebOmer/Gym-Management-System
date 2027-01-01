namespace GYM.Application.Abstractions.Caching;

/// <summary>
/// Defines operations for managing temporary data directly in Redis,
/// including storage, retrieval, expiration, and atomic operations.
/// </summary>
public interface IRedisService
{
    /// <summary>
    /// Retrieves a value from Redis using the specified key.
    /// </summary>
    /// <typeparam name="T">The expected type of the stored value.</typeparam>
    /// <param name="key">The unique Redis key.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// The deserialized value if the key exists; otherwise, the default value.
    /// </returns>
    Task<T?> GetAsync<T>(
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores a value in Redis with the specified expiration duration.
    /// Existing values associated with the same key will be overwritten.
    /// </summary>
    /// <typeparam name="T">The type of the value to store.</typeparam>
    /// <param name="key">The unique Redis key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="expiration">The duration after which the key expires.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    Task SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores a value in Redis only if the specified key does not already exist.
    /// The operation is performed atomically.
    /// </summary>
    /// <typeparam name="T">The type of the value to store.</typeparam>
    /// <param name="key">The unique Redis key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="expiration">The duration after which the key expires.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// True if the value was successfully stored; otherwise, false.
    /// </returns>
    Task<bool> SetIfNotExistsAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether a key exists in Redis.
    /// </summary>
    /// <param name="key">The Redis key to check.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// True if the key exists; otherwise, false.
    /// </returns>
    Task<bool> ExistsAsync(
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a key and its associated value from Redis.
    /// </summary>
    /// <param name="key">The Redis key to remove.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// True if the key was successfully removed; otherwise, false.
    /// </returns>
    Task<bool> RemoveAsync(
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically compares a stored value with the expected value
    /// and removes the key only if both values match.
    /// </summary>
    /// <param name="key">The Redis key containing the stored value.</param>
    /// <param name="expectedValue">The value expected to match the stored value.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// True if the values matched and the key was removed;
    /// otherwise, false.
    /// </returns>
    Task<bool> ConsumeIfMatchesAsync(
        string key,
        string expectedValue,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically increments a counter while it remains below the specified limit.
    /// The counter expires after the specified duration from its first increment.
    /// </summary>
    /// <param name="key">The Redis counter key.</param>
    /// <param name="limit">The maximum number of allowed increments.</param>
    /// <param name="expiration">The counter lifetime from its first increment.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>True when the counter was incremented; otherwise, false.</returns>
    Task<bool> TryIncrementIfBelowLimitAsync(
        string key,
        int limit,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores a verification token and invalidates the previously issued token
    /// for the same person.
    /// </summary>
    /// <param name="personId">The person associated with the token.</param>
    /// <param name="tokenHash">The hash used to look up the token.</param>
    /// <param name="emailHash">A hash of the email address verified by this token.</param>
    /// <param name="expiration">The token lifetime.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    Task StoreEmailVerificationTokenAsync(
        int personId,
        string tokenHash,
        string emailHash,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically consumes the active verification token if it has not expired
    /// or already been used.
    /// </summary>
    /// <param name="tokenHash">The hash used to look up the token.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The token data when consumed; otherwise, null.</returns>
    Task<EmailVerificationTokenData?> ConsumeEmailVerificationTokenAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores a password reset token hash and invalidates any previously active
    /// password reset token for the same user.
    /// </summary>
    /// <param name="userId">The user associated with the token.</param>
    /// <param name="tokenHash">The hash used to look up the token.</param>
    /// <param name="expiration">The token lifetime.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    Task StorePasswordResetTokenAsync(
        int userId,
        string tokenHash,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates that a password reset token hash exists and is still the active
    /// token for its user without consuming it.
    /// </summary>
    /// <param name="tokenHash">The hash used to look up the token.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The associated user ID if valid; otherwise, null.</returns>
    Task<int?> GetPasswordResetTokenUserIdAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically validates and consumes the active password reset token if it
    /// has not expired or already been used.
    /// </summary>
    /// <param name="tokenHash">The hash used to look up the token.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The associated user ID when consumed; otherwise, null.</returns>
    Task<int?> ConsumePasswordResetTokenAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);
}