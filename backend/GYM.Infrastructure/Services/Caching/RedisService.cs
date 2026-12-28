namespace GYM.Infrastructure.Services.Caching;

using GYM.Application.Abstractions.Caching;
using StackExchange.Redis;
using System.Text.Json;

public sealed class RedisService(
    IConnectionMultiplexer redis)
    : IRedisService
{
    private readonly IDatabase _database = redis.GetDatabase();

    private const string KeyPrefix = "GYM:";

    public async Task<T?> GetAsync<T>(
        string key,
        CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(
            GetKey(key));

        if (value.IsNull)
            return default;

        return JsonSerializer.Deserialize<T>((string)value!);
    }

    public Task SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        var serializedValue = JsonSerializer.Serialize(value);

        return _database.StringSetAsync(
            GetKey(key),
            serializedValue,
            expiration);
    }

    public Task<bool> SetIfNotExistsAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        var serializedValue = JsonSerializer.Serialize(value);

        return _database.StringSetAsync(
            GetKey(key),
            serializedValue,
            expiration,
            When.NotExists);
    }

    public Task<bool> ExistsAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        return _database.KeyExistsAsync(GetKey(key));
    }

    public Task<bool> RemoveAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        return _database.KeyDeleteAsync(GetKey(key));
    }

    public async Task<bool> ConsumeIfMatchesAsync(
        string key,
        string expectedValue,
        CancellationToken cancellationToken = default)
    {
        const string script = """
            local value = redis.call('GET', KEYS[1])

            if value == ARGV[1] then
                return redis.call('DEL', KEYS[1])
            end

            return 0
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [GetKey(key)],
            [expectedValue]);

        return (long)result == 1;
    }

    private static RedisKey GetKey(string key)
    {
        return $"{KeyPrefix}{key}";
    }
}