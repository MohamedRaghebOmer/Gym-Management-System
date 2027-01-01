namespace GYM.Application.Abstractions.Caching;

/// <summary>
/// Defines operations for managing application data caching
/// using HybridCache, which combines in-memory and distributed caching.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Retrieves a cached value or creates and caches it
    /// using the provided factory when it does not exist.
    /// </summary>
    /// <typeparam name="T">The type of the cached value.</typeparam>
    /// <param name="key">The unique cache key.</param>
    /// <param name="factory">
    /// The asynchronous function used to retrieve the value
    /// when it is not available in the cache.
    /// </param>
    /// <param name="expiration">
    /// The expiration duration for the distributed cache entry.
    /// Defaults to 30 minutes when not specified.
    /// </param>
    /// <param name="localCacheExpiration">
    /// The expiration duration for the local in-memory cache entry.
    /// Defaults to 5 minutes when not specified.
    /// </param>
    /// <param name="tags">
    /// Optional tags used to group related cache entries
    /// for bulk invalidation.
    /// </param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// The cached value or the value created by the factory.
    /// </returns>
    ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        TimeSpan? expiration = null,
        TimeSpan? localCacheExpiration = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a specific entry from the cache.
    /// </summary>
    /// <param name="key">The unique cache key to remove.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    ValueTask RemoveAsync(
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all cache entries associated with the specified tag.
    /// </summary>
    /// <param name="tag">The tag identifying the cache entries to invalidate.</param>
    /// <param name="cancellationToken">
    /// A token used to cancel the asynchronous operation.
    /// </param>
    ValueTask RemoveByTagAsync(
        string tag,
        CancellationToken cancellationToken = default);
}