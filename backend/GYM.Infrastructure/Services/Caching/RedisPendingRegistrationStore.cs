using System.Globalization;
using System.Text.Json;
using GYM.Application.Abstractions.Caching;
using StackExchange.Redis;

namespace GYM.Infrastructure.Services.Caching;

public sealed class RedisPendingRegistrationStore(
    IConnectionMultiplexer redis)
    : IPendingRegistrationStore
{
    private const string KeyPrefix = "GYM:";
    private readonly IDatabase _database = redis.GetDatabase();

    public async Task<PendingRegistrationCreationResult> TryCreateAsync(
        PendingRegistrationData registration,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ValidateLockAndExpiration(lockId, expiration);

        const string script = """
            if redis.call('EXISTS', KEYS[1]) == 1 then
                return 1
            end

            redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[4])
            redis.call('SET', KEYS[2], ARGV[2], 'PX', ARGV[4])
            redis.call('SET', KEYS[3], ARGV[3], 'PX', ARGV[4])

            return 0
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [
                GetEmailIndexKey(registration.EmailHash),
                GetRegistrationKey(registration.RegistrationId),
                GetLockKey(registration.RegistrationId)
            ],
            [
                FormatRegistrationId(registration.RegistrationId),
                JsonSerializer.Serialize(registration),
                lockId,
                (long)expiration.TotalMilliseconds
            ]);

        return (long)result switch
        {
            0 => PendingRegistrationCreationResult.Created,
            1 => PendingRegistrationCreationResult.EmailAlreadyPending,
            _ => throw new InvalidOperationException(
                "Redis returned an unknown pending registration result.")
        };
    }

    public async Task<PendingRegistrationData?> GetByIdAsync(
        Guid registrationId,
        CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(
            GetRegistrationKey(registrationId));

        return DeserializeRegistration(value);
    }

    public async Task<PendingRegistrationData?> GetByEmailHashAsync(
        string emailHash,
        CancellationToken cancellationToken = default)
    {
        var registrationIdValue = await _database.StringGetAsync(
            GetEmailIndexKey(emailHash));

        if (registrationIdValue.IsNull)
            return null;

        if (!Guid.TryParseExact(
                (string)registrationIdValue!,
                "N",
                out var registrationId))
        {
            throw new InvalidOperationException(
                "The pending registration email index stored in Redis is invalid.");
        }

        var registration = await GetByIdAsync(registrationId, cancellationToken);
        if (registration is not null &&
            registration.EmailHash != emailHash)
        {
            throw new InvalidOperationException(
                "The pending registration email index does not match its stored data.");
        }

        return registration;
    }

    public Task<bool> TryAcquireLockAsync(
        Guid registrationId,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ValidateLockAndExpiration(lockId, expiration);

        return _database.StringSetAsync(
            GetLockKey(registrationId),
            lockId,
            expiration,
            When.NotExists);
    }

    public async Task<bool> UpdateAsync(
        PendingRegistrationData registration,
        string lockId,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        ValidateLockAndExpiration(lockId, expiration);

        const string script = """
            if redis.call('GET', KEYS[1]) ~= ARGV[1] or
               redis.call('EXISTS', KEYS[2]) == 0 then
                return 0
            end

            redis.call('SET', KEYS[2], ARGV[2], 'PX', ARGV[4])
            redis.call('SET', KEYS[3], ARGV[3], 'PX', ARGV[4])

            return 1
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [
                GetLockKey(registration.RegistrationId),
                GetRegistrationKey(registration.RegistrationId),
                GetEmailIndexKey(registration.EmailHash)
            ],
            [
                lockId,
                JsonSerializer.Serialize(registration),
                FormatRegistrationId(registration.RegistrationId),
                (long)expiration.TotalMilliseconds
            ]);

        return (long)result == 1;
    }

    public async Task<bool> CompleteAsync(
        PendingRegistrationData registration,
        string lockId,
        CancellationToken cancellationToken = default)
    {
        const string script = """
            if redis.call('GET', KEYS[1]) ~= ARGV[1] or
               redis.call('EXISTS', KEYS[2]) == 0 then
                return 0
            end

            redis.call('DEL', KEYS[1], KEYS[2], KEYS[3])
            return 1
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [
                GetLockKey(registration.RegistrationId),
                GetRegistrationKey(registration.RegistrationId),
                GetEmailIndexKey(registration.EmailHash)
            ],
            [lockId]);

        return (long)result == 1;
    }

    public async Task<bool> ReleaseLockAsync(
        Guid registrationId,
        string lockId,
        CancellationToken cancellationToken = default)
    {
        const string script = """
            if redis.call('GET', KEYS[1]) == ARGV[1] then
                return redis.call('DEL', KEYS[1])
            end

            return 0
            """;

        var result = await _database.ScriptEvaluateAsync(
            script,
            [GetLockKey(registrationId)],
            [lockId]);

        return (long)result == 1;
    }

    private static PendingRegistrationData? DeserializeRegistration(
        RedisValue value)
    {
        if (value.IsNull)
            return null;

        var registration = JsonSerializer.Deserialize<PendingRegistrationData>(
            (string)value!);

        if (registration is null || registration.RegistrationId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "The pending registration stored in Redis is invalid.");
        }

        return registration;
    }

    private static void ValidateLockAndExpiration(string lockId, TimeSpan expiration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockId);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);
    }

    private static RedisKey GetEmailIndexKey(string emailHash) =>
        GetKey($"auth:pending-registration:email:{emailHash}");

    private static RedisKey GetRegistrationKey(Guid registrationId) =>
        GetKey($"auth:pending-registration:data:{FormatRegistrationId(registrationId)}");

    private static RedisKey GetLockKey(Guid registrationId) =>
        GetKey($"auth:pending-registration:lock:{FormatRegistrationId(registrationId)}");

    private static RedisKey GetKey(string key) => $"{KeyPrefix}{key}";

    private static string FormatRegistrationId(Guid registrationId) =>
        registrationId.ToString("N", CultureInfo.InvariantCulture);
}
