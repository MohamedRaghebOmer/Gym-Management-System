using Npgsql;
using StackExchange.Redis;

namespace GYM.Infrastructure.Extensions;

public static class ConnectionStringNormalizer
{
    public static string NormalizePostgresConnectionString(string? rawConnectionString)
    {
        if (string.IsNullOrWhiteSpace(rawConnectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing.");
        }

        var trimmed = rawConnectionString.Trim();

        if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException(
                "PostgreSQL connection URI is invalid.");
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'))
        };

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            var separatorIndex = uri.UserInfo.IndexOf(':');
            if (separatorIndex >= 0)
            {
                builder.Username = Uri.UnescapeDataString(uri.UserInfo[..separatorIndex]);
                builder.Password = Uri.UnescapeDataString(uri.UserInfo[(separatorIndex + 1)..]);
            }
            else
            {
                builder.Username = Uri.UnescapeDataString(uri.UserInfo);
            }
        }

        var sslModeSet = false;
        if (!string.IsNullOrEmpty(uri.Query))
        {
            var query = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in query)
            {
                var eqIndex = pair.IndexOf('=');
                if (eqIndex <= 0)
                    continue;

                var key = Uri.UnescapeDataString(pair[..eqIndex]).Trim().ToLowerInvariant();
                var value = Uri.UnescapeDataString(pair[(eqIndex + 1)..]).Trim();

                switch (key)
                {
                    case "sslmode":
                        builder.SslMode = ParseSslMode(value);
                        sslModeSet = true;
                        break;
                    case "channel_binding":
                        builder.ChannelBinding = ParseChannelBinding(value);
                        break;
                    case "pooling":
                        if (bool.TryParse(value, out var pooling))
                            builder.Pooling = pooling;
                        break;
                    case "timeout":
                    case "connect_timeout":
                        if (int.TryParse(value, out var timeout))
                            builder.Timeout = timeout;
                        break;
                    case "command timeout":
                    case "command_timeout":
                        if (int.TryParse(value, out var commandTimeout))
                            builder.CommandTimeout = commandTimeout;
                        break;
                }
            }
        }

        if (!sslModeSet && !IsLocalHost(uri.Host))
            builder.SslMode = SslMode.Require;

        return builder.ConnectionString;
    }

    public static ConfigurationOptions ParseRedisConfiguration(string? rawConnectionString)
    {
        if (string.IsNullOrWhiteSpace(rawConnectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'Redis' is missing.");
        }

        var trimmed = rawConnectionString.Trim();

        if (!trimmed.StartsWith("redis://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("rediss://", StringComparison.OrdinalIgnoreCase))
        {
            return ConfigurationOptions.Parse(trimmed);
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException(
                "Redis connection URI is invalid.");
        }

        var isTls = uri.Scheme.Equals("rediss", StringComparison.OrdinalIgnoreCase);
        var options = new ConfigurationOptions
        {
            Ssl = isTls,
            AbortOnConnectFail = false
        };

        options.EndPoints.Add(uri.Host, uri.Port > 0 ? uri.Port : 6379);

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            var separatorIndex = uri.UserInfo.IndexOf(':');
            if (separatorIndex >= 0)
            {
                var user = Uri.UnescapeDataString(uri.UserInfo[..separatorIndex]);
                var password = Uri.UnescapeDataString(uri.UserInfo[(separatorIndex + 1)..]);

                if (!string.IsNullOrEmpty(user))
                    options.User = user;
                if (!string.IsNullOrEmpty(password))
                    options.Password = password;
            }
            else
            {
                options.Password = Uri.UnescapeDataString(uri.UserInfo);
            }
        }

        return options;
    }

    private static SslMode ParseSslMode(string value) =>
        value.ToLowerInvariant() switch
        {
            "disable" => SslMode.Disable,
            "allow" => SslMode.Allow,
            "prefer" => SslMode.Prefer,
            "require" => SslMode.Require,
            "verify-ca" => SslMode.VerifyCA,
            "verify-full" => SslMode.VerifyFull,
            _ => throw new InvalidOperationException(
                $"Unsupported PostgreSQL sslmode value '{value}'.")
        };

    private static ChannelBinding ParseChannelBinding(string value) =>
        value.ToLowerInvariant() switch
        {
            "disable" => ChannelBinding.Disable,
            "prefer" => ChannelBinding.Prefer,
            "require" => ChannelBinding.Require,
            _ => throw new InvalidOperationException(
                $"Unsupported PostgreSQL channel_binding value '{value}'.")
        };

    private static bool IsLocalHost(string host) =>
        host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
        host.Equals("127.0.0.1", StringComparison.Ordinal) ||
        host.Equals("::1", StringComparison.Ordinal) ||
        host.Equals("gym.postgres", StringComparison.OrdinalIgnoreCase);
}
