using GYM.Infrastructure.Services.Email;

namespace GYM.API.Extensions;

internal sealed class EmailVerificationUrlResolver(
    IHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor) : IEmailVerificationUrlResolver
{
    private const string DefaultDevelopmentOrigin = "http://localhost:5173";
    private const string VerifyEmailPath = "/verify-email";
    private const string ResetPasswordPath = "/reset-password";

    public string ResolveVerificationUrl(string configuredUrl) =>
        ResolveUrl(configuredUrl, VerifyEmailPath);

    public string ResolveResetPasswordUrl(string configuredUrl) =>
        ResolveUrl(configuredUrl, ResetPasswordPath);

    private string ResolveUrl(string configuredUrl, string path)
    {
        if (!environment.IsDevelopment())
            return configuredUrl;

        var request = httpContextAccessor.HttpContext?.Request;
        var origin = request?.Headers.Origin.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(origin))
        {
            var referer = request?.Headers.Referer.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(referer) &&
                Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
            {
                origin = refererUri.GetLeftPart(UriPartial.Authority);
            }
        }

        if (!string.IsNullOrWhiteSpace(origin) &&
            Uri.TryCreate(origin, UriKind.Absolute, out var originUri) &&
            originUri.Scheme is ("http" or "https") &&
            originUri.IsLoopback)
        {
            var builder = new UriBuilder(originUri.Scheme, originUri.Host, originUri.Port, path);
            return builder.Uri.AbsoluteUri;
        }

        return $"{DefaultDevelopmentOrigin}{path}";
    }
}
