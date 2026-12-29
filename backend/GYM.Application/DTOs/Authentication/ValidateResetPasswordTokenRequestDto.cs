using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record ValidateResetPasswordTokenRequestDto(
    [property: Required]
    [property: MaxLength(256)]
    string Token
);
