using GYM.API.Authentication;
using GYM.API.Extensions;
using GYM.Application.DTOs.Authentication;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Errors;
using GYM.Domain.Shared;

namespace GYM.API.Endpoints.V1;

internal static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("auth")
            .WithTags("Authentication");

        group.MapPost("register", RegisterAsync)
            .AllowAnonymous()
            .WithName("Register");

        group.MapPost("complete-registration", CompleteRegistrationAsync)
            .AllowAnonymous()
            .WithName("CompleteRegistration");

        group.MapPost("login", LoginAsync)
            .AllowAnonymous()
            .WithName("Login");

        group.MapPost("google", GoogleLoginAsync)
            .AllowAnonymous()
            .WithName("GoogleLogin");

        group.MapPost("verify-email", VerifyEmailAsync)
            .AllowAnonymous()
            .WithName("VerifyEmail");

        group.MapPost("resend-verification", ResendEmailVerificationAsync)
            .AllowAnonymous()
            .WithName("ResendEmailVerification");

        group.MapPost("refresh", RefreshAsync)
            .AllowAnonymous()
            .WithName("RefreshToken");

        group.MapPost("logout", LogoutAsync)
            .AllowAnonymous()
            .WithName("Logout");

        group.MapPost("forgot-password", ForgotPasswordAsync)
            .AllowAnonymous()
            .WithName("ForgotPassword");

        group.MapPost("validate-reset-token", ValidateResetTokenAsync)
            .AllowAnonymous()
            .WithName("ValidateResetToken");

        group.MapPost("reset-password", ResetPasswordAsync)
            .AllowAnonymous()
            .WithName("ResetPassword");

        return app;
    }

    private static async Task<IResult> RegisterAsync(
        InitiateRegistrationRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.InitiateRegistrationAsync(
            request,
            cancellationToken);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ToErrorHttpResult(result.Error);
    }

    private static async Task<IResult> CompleteRegistrationAsync(
        RegisterRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.CompleteRegistrationAsync(
            request,
            cancellationToken);

        return ToHttpResult(result, httpContext, environment, configuration);
    }

    private static async Task<IResult> LoginAsync(
        LoginRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.LoginAsync(
            request,
            cancellationToken);

        return ToHttpResult(result, httpContext, environment, configuration);
    }

    private static async Task<IResult> GoogleLoginAsync(
        GoogleLoginRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        if (!CorsExtensions.IsTrustedGoogleRedirectUri(request.RedirectUri, environment))
            return Results.BadRequest("Invalid Google redirect URI.");

        var result = await authService.LoginWithGoogleAsync(
            request,
            cancellationToken);

        if (result.IsFailure)
            return ToErrorHttpResult(result.Error);

        if (result.Value.RefreshToken is not null &&
            result.Value.RefreshTokenExpiresAtUtc is { } expiresAtUtc)
        {
            httpContext.Response.Cookies.Append(
                RefreshCookieOptions.Name,
                result.Value.RefreshToken,
                RefreshCookieOptions.Create(
                    environment,
                    configuration,
                    result.Value.RememberMe ? expiresAtUtc : null));
        }

        return Results.Ok(result.Value.Response);
    }

    private static async Task<IResult> VerifyEmailAsync(
        VerifyEmailRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.VerifyEmailAsync(
            request.Token,
            cancellationToken);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ToErrorHttpResult(result.Error);
    }

    private static async Task<IResult> ResendEmailVerificationAsync(
        ResendEmailVerificationRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.ResendEmailVerificationAsync(
            request.Email,
            cancellationToken);

        // Keep resend throttling indistinguishable from unknown or verified addresses.
        if (result.IsSuccess ||
            result.Error == DomainErrors.Entities.Person.EmailVerification.ResendTooSoon ||
            result.Error == DomainErrors.Entities.Person.EmailVerification.ResendLimitExceeded)
        {
            return Results.NoContent();
        }

        return ToErrorHttpResult(result.Error);
    }

    private static async Task<IResult> RefreshAsync(
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        if (!httpContext.Request.Cookies.TryGetValue(
                RefreshCookieOptions.Name,
                out var refreshToken) ||
            string.IsNullOrWhiteSpace(refreshToken))
        {
            httpContext.Response.Cookies.Delete(
                RefreshCookieOptions.Name,
                RefreshCookieOptions.CreateDeletion(environment, configuration));
            return Results.BadRequest("Refresh token is missing.");
        }

        var result = await authService.RefreshAsync(
            refreshToken,
            cancellationToken);

        if (result.IsFailure)
            httpContext.Response.Cookies.Delete(
                RefreshCookieOptions.Name,
                RefreshCookieOptions.CreateDeletion(environment, configuration));

        return ToHttpResult(result, httpContext, environment, configuration);
    }

    private static async Task<IResult> LogoutAsync(
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        if (httpContext.Request.Cookies.TryGetValue(
                RefreshCookieOptions.Name,
                out var refreshToken) &&
            !string.IsNullOrWhiteSpace(refreshToken))
            await authService.LogoutAsync(
                refreshToken,
                cancellationToken);

        httpContext.Response.Cookies.Delete(
            RefreshCookieOptions.Name,
            RefreshCookieOptions.CreateDeletion(environment, configuration));

        return Results.Ok();
    }

    private static async Task<IResult> ForgotPasswordAsync(
        ForgotPasswordRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.RequestPasswordResetAsync(
            request,
            cancellationToken);

        // Keep throttling indistinguishable from unknown or valid accounts.
        if (result.IsSuccess ||
            result.Error == GYM.Application.Errors.ServiceErrors.PasswordReset.ResendTooSoon ||
            result.Error == GYM.Application.Errors.ServiceErrors.PasswordReset.ResendLimitExceeded)
        {
            return Results.Accepted();
        }

        return ToErrorHttpResult(result.Error);
    }

    private static async Task<IResult> ValidateResetTokenAsync(
        ValidateResetPasswordTokenRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.ValidatePasswordResetTokenAsync(
            request.Token,
            cancellationToken);

        return result.IsSuccess
            ? Results.NoContent()
            : ToErrorHttpResult(result.Error);
    }

    private static async Task<IResult> ResetPasswordAsync(
        ResetPasswordRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.ResetPasswordAsync(
            request,
            cancellationToken);

        return result.IsSuccess
            ? Results.NoContent()
            : ToErrorHttpResult(result.Error);
    }

    private static IResult ToHttpResult(
        Result<AuthResultDto> result,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        if (result.IsSuccess)
        {
            httpContext.Response.Cookies.Append(
                RefreshCookieOptions.Name,
                result.Value.RefreshToken,
                RefreshCookieOptions.Create(
                    environment,
                    configuration,
                    result.Value.RememberMe
                        ? result.Value.RefreshTokenExpiresAtUtc
                        : null));

            return Results.Ok(result.Value.Response);
        }

        return ToErrorHttpResult(result.Error);
    }

    private static IResult ToErrorHttpResult(Error error)
    {
        if (error is ValidationErrors validationErrors)
            return Results.ValidationProblem(
                validationErrors.ToDictionary());

        return Results.BadRequest(error.Message);
    }
}