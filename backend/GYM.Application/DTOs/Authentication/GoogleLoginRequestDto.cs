namespace GYM.Application.DTOs.Authentication;

public sealed record GoogleLoginRequestDto(
    string Code,
    bool RememberMe = false,
    string? RedirectUri = null);
