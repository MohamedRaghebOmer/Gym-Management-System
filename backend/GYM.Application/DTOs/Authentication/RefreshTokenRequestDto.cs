using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record RefreshTokenRequestDto(
    [property: Required]
    [property: StringLength(86)] // The length of a JWT token is typically 86 characters.
    string RefreshToken
);