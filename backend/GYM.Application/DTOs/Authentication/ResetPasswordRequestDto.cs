using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record ResetPasswordRequestDto(
    [property: Required]
    [property: MaxLength(256)]
    string Token,
    [property: Required]
    [property: MaxLength(128)]
    string NewPassword
);
