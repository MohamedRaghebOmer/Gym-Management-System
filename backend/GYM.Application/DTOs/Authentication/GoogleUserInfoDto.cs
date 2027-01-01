namespace GYM.Application.DTOs.Authentication;

public sealed record GoogleUserInfoDto(
    string Email,
    bool EmailVerified,
    string? Name);
