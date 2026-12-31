using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace GYM.API.HealthChecks;

internal sealed class RedisHealthCheck(
    IConnectionMultiplexer redis) : IHealthCheck
{
    private static readonly TimeSpan PingTimeout = TimeSpan.FromSeconds(5);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!redis.IsConnected)
            {
                return HealthCheckResult.Unhealthy("Redis multiplexer is not connected.");
            }

            var latency = await redis.GetDatabase()
                .PingAsync()
                .WaitAsync(PingTimeout, cancellationToken);

            return HealthCheckResult.Healthy(
                $"Redis ping succeeded in {latency.TotalMilliseconds:F1} ms.");
        }
        catch (TimeoutException ex)
        {
            return HealthCheckResult.Unhealthy(
                "Redis ping timed out.",
                ex);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return HealthCheckResult.Unhealthy("Redis health check was cancelled.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                $"Redis health check failed ({ex.GetType().Name}).");
        }
    }
}
