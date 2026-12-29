using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record ForgotPasswordRequestDto(
    [property: Required]
    [property: EmailAddress]
    [property: MaxLength(Domain.ValueObjects.Email.MaxLength)]
    string Email
);
