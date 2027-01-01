using GYM.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Hybrid;

namespace GYM.Infrastructure.Services.Caching;

public sealed class CacheService(HybridCache hybridCache)
    : ICacheService
{
    public ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        TimeSpan? expiration = null,
        TimeSpan? localCacheExpiration = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        var options = new HybridCacheEntryOptions
        {
            Expiration = expiration ?? TimeSpan.FromMinutes(30),
            LocalCacheExpiration = localCacheExpiration ?? TimeSpan.FromMinutes(5)
        };

        return hybridCache.GetOrCreateAsync(
            key,
            factory,
            options,
            tags,
            cancellationToken);
    }

    public ValueTask RemoveAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        return hybridCache.RemoveAsync(key, cancellationToken);
    }

    public ValueTask RemoveByTagAsync(
        string tag,
        CancellationToken cancellationToken = default)
    {
        return hybridCache.RemoveByTagAsync(tag, cancellationToken);
    }
}