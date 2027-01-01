namespace GYM.API.Extensions;

internal static class CorsExtensions
{
    private static readonly string[] DevelopmentOrigins =
    [
        "http://localhost:5173",
        "http://localhost:3000",
        "https://localhost:7141",
        "https://localhost:8080",
        "https://localhost:8081"
    ];

    private static readonly string[] ProductionOrigins =
    [
        "https://gym.mohamedragheb.dev"
    ];

    public static IServiceCollection AddApiCors(
        this IServiceCollection services,
        IHostEnvironment environment)
    {
        var origins = environment.IsDevelopment()
            ? DevelopmentOrigins
            : ProductionOrigins;

        services.AddCors(options =>
        {
            options.AddPolicy("GymClient", policy =>
            {
                policy
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }

    public static bool IsTrustedOrigin(
        HttpContext context,
        IHostEnvironment environment)
    {
        var origin = context.Request.Headers.Origin.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(origin))
        {
            var referer = context.Request.Headers.Referer.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(referer))
                return false;

            if (!Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
                return false;

            origin = $"{refererUri.Scheme}://{refererUri.Authority}";
        }

        var trustedOrigins = environment.IsDevelopment()
            ? DevelopmentOrigins
            : ProductionOrigins;

        return trustedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase);
    }

    public static bool IsTrustedGoogleRedirectUri(
        string? redirectUri,
        IHostEnvironment environment)
    {
        if (string.IsNullOrWhiteSpace(redirectUri))
            return true;

        if (string.Equals(redirectUri.Trim(), "postmessage", StringComparison.Ordinal))
            return true;

        if (!Uri.TryCreate(redirectUri.Trim(), UriKind.Absolute, out var uri))
            return false;

        if (uri.Scheme is not ("http" or "https"))
            return false;

        if (!string.Equals(uri.AbsolutePath, "/auth/google/callback", StringComparison.Ordinal))
            return false;

        var origin = $"{uri.Scheme}://{uri.Authority}";
        var trustedOrigins = environment.IsDevelopment()
            ? DevelopmentOrigins
            : ProductionOrigins;

        return trustedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase);
    }
}