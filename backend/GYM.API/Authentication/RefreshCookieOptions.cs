namespace GYM.API.Authentication;

internal static class RefreshCookieOptions
{
    public const string Name = "refreshToken";
    public const string Path = "/api/v1/auth";

    public static CookieOptions Create(
        IHostEnvironment environment,
        IConfiguration configuration,
        DateTimeOffset? expiresAtUtc = null)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = IsSecure(environment, configuration),
            SameSite = environment.IsDevelopment()
                ? SameSiteMode.None
                : SameSiteMode.Lax,
            Path = Path,
            Expires = expiresAtUtc,
            IsEssential = true
        };
    }

    public static CookieOptions CreateDeletion(
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = IsSecure(environment, configuration),
            SameSite = environment.IsDevelopment()
                ? SameSiteMode.None
                : SameSiteMode.Lax,
            Path = Path,
            Expires = DateTimeOffset.UnixEpoch,
            IsEssential = true
        };
    }

    private static bool IsSecure(
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        if (bool.TryParse(
                configuration["RefreshCookie:Secure"],
                out var configuredSecure))
        {
            return configuredSecure;
        }

        return true;
    }
}
