using System.Net.Mail;

namespace GYM.Infrastructure.Services.Email;

public sealed class ResendEmailOptions
{
    public const string SectionName = "Email";
    public const string DefaultBaseUrl = "https://api.resend.com/";
    public const string DefaultFromEmail = "noreply@mail.mohamedragheb.dev";
    public const string DefaultFromName = "GYM Management";

    public string ApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = DefaultBaseUrl;

    public string FromEmail { get; set; } = DefaultFromEmail;

    public string FromName { get; set; } = DefaultFromName;

    public string VerificationUrl { get; set; } = string.Empty;

    public string? ResetPasswordUrl { get; set; }

    public int TimeoutSeconds { get; set; } = 15;

    public int MaxRetryAttempts { get; set; } = 3;

    public string ResolveResetPasswordUrl()
    {
        if (!string.IsNullOrWhiteSpace(ResetPasswordUrl))
            return ResetPasswordUrl;

        var builder = new UriBuilder(VerificationUrl)
        {
            Path = "/reset-password",
            Query = string.Empty,
            Fragment = string.Empty
        };

        return builder.Uri.AbsoluteUri;
    }

    public string? GetValidationError()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
            return "Resend API key is not configured (set RESEND_API_KEY).";

        if (string.IsNullOrWhiteSpace(BaseUrl) ||
            !Uri.TryCreate(BaseUrl, UriKind.Absolute, out var baseUri) ||
            baseUri.Scheme is not ("https" or "http"))
        {
            return "Resend API base URL must be an absolute HTTP or HTTPS URL.";
        }

        if (!MailAddress.TryCreate(FromEmail, out _))
            return "Email sender address is invalid.";

        if (string.IsNullOrWhiteSpace(FromName))
            return "Email sender name is not configured.";

        if (string.IsNullOrWhiteSpace(VerificationUrl) ||
            !Uri.TryCreate(VerificationUrl, UriKind.Absolute, out var verificationUri) ||
            verificationUri.Scheme is not ("https" or "http"))
        {
            return "Email verification URL must be an absolute HTTP or HTTPS URL.";
        }

        if (!string.IsNullOrWhiteSpace(ResetPasswordUrl) &&
            (!Uri.TryCreate(ResetPasswordUrl, UriKind.Absolute, out var resetUri) ||
             resetUri.Scheme is not ("https" or "http")))
        {
            return "Password reset URL must be an absolute HTTP or HTTPS URL.";
        }

        if (TimeoutSeconds is < 1 or > 120)
            return "Email HTTP timeout must be between 1 and 120 seconds.";

        if (MaxRetryAttempts is < 0 or > 5)
            return "Email max retry attempts must be between 0 and 5.";

        return null;
    }
}
