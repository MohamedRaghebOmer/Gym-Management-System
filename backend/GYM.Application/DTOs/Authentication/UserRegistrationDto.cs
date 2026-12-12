using System.ComponentModel.DataAnnotations;

namespace GYM.Application.DTOs.Authentication;

public sealed record UserRegistrationDto(
    [property: Required]
    [property: MinLength(Domain.Entities.User.Constants.UsernameMinLength)]
    [property: MaxLength(Domain.Entities.User.Constants.UsernameMaxLength)]
    string Username,
    [property: Required]
    [property: MinLength(12)]
    [property: MaxLength(128)]
    string Password
);