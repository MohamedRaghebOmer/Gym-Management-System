namespace GYM.Application.DTOs.Authentication;

public sealed record VerifyEmailResponseDto(
    string? RegistrationToken,
    string? Email
);
