using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record VerifyEmailRequestDto(
    [property: Required]
    [property: MaxLength(128)]
    string Token
);
