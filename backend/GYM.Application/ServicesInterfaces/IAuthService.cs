using GYM.Application.DTOs.Authentication;
using GYM.Domain.Shared;

namespace GYM.Application.ServicesInterfaces;

public interface IAuthService
{
    Task<Result<AuthResultDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResultDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResultDto>> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    );

    Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    );
}