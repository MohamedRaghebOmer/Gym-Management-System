using GYM.Application.DTOs.Authentication;
using GYM.Domain.Shared;

namespace GYM.Application.ServicesInterfaces;

public interface IAuthService
{
    Task<Result<InitiateRegistrationResponseDto>> InitiateRegistrationAsync(
        InitiateRegistrationRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResultDto>> CompleteRegistrationAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<VerifyEmailResponseDto>> VerifyEmailAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task<Result> ResendEmailVerificationAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task<Result<AuthResultDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result<GoogleAuthResultDto>> LoginWithGoogleAsync(
        GoogleLoginRequestDto request,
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

    Task<Result> RequestPasswordResetAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<Result> ValidatePasswordResetTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task<Result> ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default
    );
}