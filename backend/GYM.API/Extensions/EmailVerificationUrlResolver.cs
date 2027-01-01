using GYM.Infrastructure.Services.Email;

namespace GYM.API.Extensions;

internal sealed class EmailVerificationUrlResolver(
    IHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor) : IEmailVerificationUrlResolver
{
    private const string DefaultDevelopmentVerificationUrl =
        "http://localhost:5173/verify-email";

    public string ResolveVerificationUrl(string configuredUrl)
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
            var builder = new UriBuilder(originUri.Scheme, originUri.Host, originUri.Port, "/verify-email");
            return builder.Uri.AbsoluteUri;
        }

        return DefaultDevelopmentVerificationUrl;
    }
}
