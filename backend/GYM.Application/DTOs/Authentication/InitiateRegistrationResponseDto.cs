namespace GYM.Application.DTOs.Authentication;

public sealed record InitiateRegistrationResponseDto(
    bool RequiresPassword
);
