using GYM.API.Authentication;
using GYM.API.Extensions;
using GYM.Application.DTOs.Authentication;
using GYM.Application.ServicesInterfaces;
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

        group.MapPost("login", LoginAsync)
            .AllowAnonymous()
            .WithName("Login");

        group.MapPost("refresh", RefreshAsync)
            .AllowAnonymous()
            .WithName("RefreshToken");

        group.MapPost("logout", LogoutAsync)
            .AllowAnonymous()
            .WithName("Logout");

        return app;
    }

    private static async Task<IResult> RegisterAsync(
        RegisterRequestDto request,
        IAuthService authService,
        HttpContext httpContext,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!CorsExtensions.IsTrustedOrigin(httpContext, environment))
            return Results.StatusCode(StatusCodes.Status403Forbidden);

        var result = await authService.RegisterAsync(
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

        if (result.Error is ValidationErrors validationErrors)
            return Results.ValidationProblem(
                validationErrors.ToDictionary());

        return Results.BadRequest(result.Error.Message);
    }
}