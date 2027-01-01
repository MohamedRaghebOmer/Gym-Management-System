using System.Globalization;
using System.Text.Json;
using GYM.Application.Abstractions.Caching;
using StackExchange.Redis;

namespace GYM.Infrastructure.Services.Caching;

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

    public async Task<bool> TryIncrementIfBelowLimitAsync(
        string key,
        int limit,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);

        const string script = """
            local current = tonumber(redis.call('GET', KEYS[1]) or '0')

            if current >= tonumber(ARGV[1]) then
                return 0
            end

            local count = redis.call('INCR', KEYS[1])

            if count == 1 then
                redis.call('PEXPIRE', KEYS[1], ARGV[2])
            end

            return count
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [GetKey(key)],
            [limit, (long)expiration.TotalMilliseconds]);

        return (long)result > 0;
    }

    public async Task StoreEmailVerificationTokenAsync(
        int personId,
        string tokenHash,
        string emailHash,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(emailHash);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);

        const string script = """
            local previousTokenHash = redis.call('GET', KEYS[1])

            if previousTokenHash and previousTokenHash ~= ARGV[1] then
                redis.call('DEL', ARGV[4] .. previousTokenHash)
            end

            local tokenData = ARGV[2] .. ':' .. ARGV[3]
            redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[5])
            redis.call('SET', KEYS[2], tokenData, 'PX', ARGV[5])

            return 1
            """;

        var currentTokenKey = GetKey(GetEmailVerificationCurrentTokenKey(personId));
        var tokenLookupKey = GetKey(GetEmailVerificationTokenKey(tokenHash));
        var tokenDataKeyPrefix = GetKey("auth:email-verification:token:").ToString();

        await _database.ScriptEvaluateAsync(
            script,
            [currentTokenKey, tokenLookupKey],
            [
                tokenHash,
                personId.ToString(CultureInfo.InvariantCulture),
                emailHash,
                tokenDataKeyPrefix,
                (long)expiration.TotalMilliseconds
            ]);
    }

    public async Task<EmailVerificationTokenData?> ConsumeEmailVerificationTokenAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        var tokenLookupKey = GetKey(GetEmailVerificationTokenKey(tokenHash));
        var storedTokenData = await _database.StringGetAsync(tokenLookupKey);

        if (storedTokenData.IsNull)
            return null;

        var tokenData = ParseEmailVerificationTokenData((string)storedTokenData!);
        var currentTokenKey = GetKey(
            GetEmailVerificationCurrentTokenKey(tokenData.PersonId));

        const string script = """
            if redis.call('GET', KEYS[1]) ~= ARGV[1] or
               redis.call('GET', KEYS[2]) ~= ARGV[2] then
                return 0
            end

            redis.call('DEL', KEYS[1], KEYS[2])
            return 1
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [tokenLookupKey, currentTokenKey],
            [
                (string)storedTokenData!,
                tokenHash
            ]);

        return (long)result == 1
            ? tokenData
            : null;
    }

    public async Task StorePasswordResetTokenAsync(
        int userId,
        string tokenHash,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);

        const string script = """
            local previousTokenHash = redis.call('GET', KEYS[1])

            if previousTokenHash and previousTokenHash ~= ARGV[1] then
                redis.call('DEL', ARGV[3] .. previousTokenHash)
            end

            redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[4])
            redis.call('SET', KEYS[2], ARGV[2], 'PX', ARGV[4])

            return 1
            """;

        var currentTokenKey = GetKey(GetPasswordResetCurrentTokenKey(userId));
        var tokenLookupKey = GetKey(GetPasswordResetTokenKey(tokenHash));
        var tokenDataKeyPrefix = GetKey("auth:password-reset:token:").ToString();

        await _database.ScriptEvaluateAsync(
            script,
            [currentTokenKey, tokenLookupKey],
            [
                tokenHash,
                userId.ToString(CultureInfo.InvariantCulture),
                tokenDataKeyPrefix,
                (long)expiration.TotalMilliseconds
            ]);
    }

    public async Task<int?> GetPasswordResetTokenUserIdAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        var tokenLookupKey = GetKey(GetPasswordResetTokenKey(tokenHash));
        var storedUserId = await _database.StringGetAsync(tokenLookupKey);

        if (storedUserId.IsNull ||
            !int.TryParse(
                (string)storedUserId!,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var userId) ||
            userId <= 0)
        {
            return null;
        }

        var currentTokenKey = GetKey(GetPasswordResetCurrentTokenKey(userId));
        var currentTokenHash = await _database.StringGetAsync(currentTokenKey);

        return !currentTokenHash.IsNull &&
               string.Equals((string)currentTokenHash!, tokenHash, StringComparison.Ordinal)
            ? userId
            : null;
    }

    public async Task<int?> ConsumePasswordResetTokenAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        var tokenLookupKey = GetKey(GetPasswordResetTokenKey(tokenHash));
        var storedUserId = await _database.StringGetAsync(tokenLookupKey);

        if (storedUserId.IsNull ||
            !int.TryParse(
                (string)storedUserId!,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var userId) ||
            userId <= 0)
        {
            return null;
        }

        var currentTokenKey = GetKey(GetPasswordResetCurrentTokenKey(userId));

        const string script = """
            if redis.call('GET', KEYS[1]) ~= ARGV[1] or
               redis.call('GET', KEYS[2]) ~= ARGV[2] then
                return 0
            end

            redis.call('DEL', KEYS[1], KEYS[2])
            return 1
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [tokenLookupKey, currentTokenKey],
            [
                (string)storedUserId!,
                tokenHash
            ]);

        return (long)result == 1
            ? userId
            : null;
    }

    private static EmailVerificationTokenData ParseEmailVerificationTokenData(
        string tokenData)
    {
        var separatorIndex = tokenData.IndexOf(':');
        if (separatorIndex <= 0 ||
            !int.TryParse(
                tokenData.AsSpan(0, separatorIndex),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var personId) ||
            personId <= 0)
        {
            throw new InvalidOperationException(
                "The email verification token data stored in Redis is invalid.");
        }

        var emailHash = tokenData[(separatorIndex + 1)..];
        if (emailHash.Length != 64)
        {
            throw new InvalidOperationException(
                "The email verification token data stored in Redis is invalid.");
        }

        return new EmailVerificationTokenData(personId, emailHash);
    }

    private static string GetEmailVerificationCurrentTokenKey(int personId) =>
        $"auth:email-verification:current:{personId.ToString(CultureInfo.InvariantCulture)}";

    private static string GetEmailVerificationTokenKey(string tokenHash) =>
        $"auth:email-verification:token:{tokenHash}";

    private static string GetPasswordResetCurrentTokenKey(int userId) =>
        $"auth:password-reset:current:{userId.ToString(CultureInfo.InvariantCulture)}";

    private static string GetPasswordResetTokenKey(string tokenHash) =>
        $"auth:password-reset:token:{tokenHash}";

    private static RedisKey GetKey(string key)
    {
        return $"{KeyPrefix}{key}";
    }
}