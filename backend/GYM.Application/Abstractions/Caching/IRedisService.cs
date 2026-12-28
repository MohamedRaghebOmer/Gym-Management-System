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
}