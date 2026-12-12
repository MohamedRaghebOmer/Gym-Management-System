using GYM.Application.DTOs.Authentication;
using GYM.Domain.Shared;

namespace GYM.Application.ServicesInterfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default
    );
}