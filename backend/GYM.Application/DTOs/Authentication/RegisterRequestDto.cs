using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record RegisterRequestDto(
    [property: Required]
    [property: MaxLength(128)]
    string RegistrationToken,
    [property: Required] PersonRegistrationDto Person,
    [property: Required] UserRegistrationDto User,
    [property: Range(typeof(bool), "true", "true")]
    bool AcceptTerms
);