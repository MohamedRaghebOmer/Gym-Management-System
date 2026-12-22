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

        group.MapPost("refresh-token", RefreshTokenAsync)
            .AllowAnonymous()
            .WithName("RefreshToken");

        return app;
    }

    private static async Task<IResult> RegisterAsync(
        RegisterRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(
            request,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> LoginAsync(
        LoginRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(
            request,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(
            request,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static IResult ToHttpResult(
        Result<AuthResponseDto> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);

        if (result.Error is ValidationErrors validationErrors)
            return Results.ValidationProblem(
                validationErrors.ToDictionary());

        return Results.BadRequest(result.Error.Message);
    }
}