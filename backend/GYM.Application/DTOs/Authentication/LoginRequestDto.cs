using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record LoginRequestDto(
    [property: Required]
    [property: MaxLength(254)]
    string Identifier,
    [property: Required]
    [property: MaxLength(128)]
    string Password,
    bool RememberMe = false
);