using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record RegisterRequestDto(
    [property: Required] PersonRegistrationDto Person,
    [property: Required] UserRegistrationDto User
);