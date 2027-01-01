using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using GYM.Application.ServicesInterfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GYM.Infrastructure.Services.Email;

public sealed class ResendEmailService(
    HttpClient httpClient,
    IOptions<ResendEmailOptions> options,
    ILogger<ResendEmailService> logger,
    IEmailVerificationUrlResolver? urlResolver = null) : IEmailService
{
    private const string IdempotencyKeyHeader = "Idempotency-Key";
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan BaseRetryDelay = TimeSpan.FromMilliseconds(250);

    public async Task SendVerificationEmailAsync(
        string recipient,
        string token,
        CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        ValidateSettings(settings);

        var baseVerificationUrl = urlResolver is not null
            ? urlResolver.ResolveVerificationUrl(settings.VerificationUrl)
            : settings.VerificationUrl;

        var verificationUri = new UriBuilder(baseVerificationUrl)
        {
            Query =
                $"token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(recipient)}"
        }.Uri;

        var encodedVerificationUrl =
            HtmlEncoder.Default.Encode(verificationUri.AbsoluteUri);

        var payload = new ResendSendEmailRequest(
            From: $"{settings.FromName} <{settings.FromEmail}>",
            To: [recipient],
            Subject: "Verify your GYM Management account",
            Html: $"""
                <p>Verify your email address to activate your GYM Management account.</p>
                <p><a href="{encodedVerificationUrl}">Verify email address</a></p>
                <p>This link expires in 30 minutes. If you did not create an account, you can ignore this message.</p>
                """,
            Text: $"""
                Verify your email address to activate your GYM Management account:

                {verificationUri.AbsoluteUri}

                This link expires in 30 minutes. If you did not create an account, ignore this message.
                """);

        var idempotencyKey = CreateIdempotencyKey("verify-email", token);

        await SendWithRetryAsync(
            settings,
            payload,
            idempotencyKey,
            cancellationToken);
    }

    public async Task SendPasswordResetEmailAsync(
        string recipient,
        string token,
        CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        ValidateSettings(settings);

        var configuredResetUrl = settings.ResolveResetPasswordUrl();
        var baseResetUrl = urlResolver is not null
            ? urlResolver.ResolveResetPasswordUrl(configuredResetUrl)
            : configuredResetUrl;

        var resetUri = new UriBuilder(baseResetUrl)
        {
            Query = $"token={Uri.EscapeDataString(token)}"
        }.Uri;

        var encodedResetUrl =
            HtmlEncoder.Default.Encode(resetUri.AbsoluteUri);

        var payload = new ResendSendEmailRequest(
            From: $"{settings.FromName} <{settings.FromEmail}>",
            To: [recipient],
            Subject: "Reset your GYM Management password",
            Html: $"""
                <p>We received a request to reset the password for your GYM Management account.</p>
                <p><a href="{encodedResetUrl}">Reset Password</a></p>
                <p>This link expires in 15 minutes. If you did not request a password reset, you can safely ignore this message.</p>
                """,
            Text: $"""
                We received a request to reset the password for your GYM Management account:

                {resetUri.AbsoluteUri}

                This link expires in 15 minutes. If you did not request a password reset, you can safely ignore this message.
                """);

        var idempotencyKey = CreateIdempotencyKey("password-reset", token);

        await SendWithRetryAsync(
            settings,
            payload,
            idempotencyKey,
            cancellationToken);
    }

    private async Task SendWithRetryAsync(
        ResendEmailOptions settings,
        ResendSendEmailRequest payload,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var maxAttempts = settings.MaxRetryAttempts + 1;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "emails")
                {
                    Content = JsonContent.Create(payload)
                };

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", settings.ApiKey);
                request.Headers.TryAddWithoutValidation(
                    IdempotencyKeyHeader,
                    idempotencyKey);

                using var response = await httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content
                        .ReadFromJsonAsync<ResendSendEmailResponse>(cancellationToken);

                    logger.LogInformation(
                        "Resend email accepted with id {ResendEmailId} on attempt {Attempt}.",
                        result?.Id ?? "unknown",
                        attempt);
                    return;
                }

                var isTransient = IsTransientStatusCode(response.StatusCode);
                if (!isTransient || attempt == maxAttempts)
                {
                    logger.LogError(
                        "Resend email request failed with status {StatusCode} on attempt {Attempt}.",
                        (int)response.StatusCode,
                        attempt);

                    throw new HttpRequestException(
                        $"Resend API returned HTTP {(int)response.StatusCode}.",
                        null,
                        response.StatusCode);
                }

                var delay = GetRetryDelay(response, attempt);
                logger.LogWarning(
                    "Resend email request returned transient status {StatusCode} on attempt {Attempt}; retrying in {DelayMs}ms.",
                    (int)response.StatusCode,
                    attempt,
                    (int)delay.TotalMilliseconds);

                await Task.Delay(delay, cancellationToken);
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null && attempt < maxAttempts)
            {
                var delay = ComputeBackoffDelay(attempt);
                logger.LogWarning(
                    ex,
                    "Resend network error on attempt {Attempt}; retrying in {DelayMs}ms.",
                    attempt,
                    (int)delay.TotalMilliseconds);

                await Task.Delay(delay, cancellationToken);
            }
            catch (TaskCanceledException ex)
                when (!cancellationToken.IsCancellationRequested && attempt < maxAttempts)
            {
                var delay = ComputeBackoffDelay(attempt);
                logger.LogWarning(
                    ex,
                    "Resend request timed out on attempt {Attempt}; retrying in {DelayMs}ms.",
                    attempt,
                    (int)delay.TotalMilliseconds);

                await Task.Delay(delay, cancellationToken);
            }
        }
    }

    private static bool IsTransientStatusCode(HttpStatusCode statusCode) =>
        statusCode == HttpStatusCode.TooManyRequests || (int)statusCode >= 500;

    private static TimeSpan GetRetryDelay(HttpResponseMessage response, int attempt)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests &&
            response.Headers.RetryAfter is { } retryAfter)
        {
            if (retryAfter.Delta is { } delta && delta > TimeSpan.Zero)
                return delta > MaxRetryDelay ? MaxRetryDelay : delta;

            if (retryAfter.Date is { } retryDate)
            {
                var wait = retryDate - DateTimeOffset.UtcNow;
                if (wait > TimeSpan.Zero)
                    return wait > MaxRetryDelay ? MaxRetryDelay : wait;
            }
        }

        return ComputeBackoffDelay(attempt);
    }

    private static TimeSpan ComputeBackoffDelay(int attempt)
    {
        var multiplier = Math.Pow(2, attempt - 1);
        var delay = TimeSpan.FromMilliseconds(BaseRetryDelay.TotalMilliseconds * multiplier);
        return delay > MaxRetryDelay ? MaxRetryDelay : delay;
    }

    private static string CreateIdempotencyKey(string purpose, string material)
    {
        var hash = Convert.ToHexStringLower(
            SHA256.HashData(Encoding.UTF8.GetBytes(material)));
        return $"{purpose}/{hash}";
    }

    private static void ValidateSettings(ResendEmailOptions settings)
    {
        if (settings.GetValidationError() is { } validationError)
            throw new InvalidOperationException(validationError);
    }

    private sealed record ResendSendEmailRequest(
        [property: JsonPropertyName("from")] string From,
        [property: JsonPropertyName("to")] string[] To,
        [property: JsonPropertyName("subject")] string Subject,
        [property: JsonPropertyName("html")] string Html,
        [property: JsonPropertyName("text")] string Text);

    private sealed record ResendSendEmailResponse(
        [property: JsonPropertyName("id")] string? Id);
}
