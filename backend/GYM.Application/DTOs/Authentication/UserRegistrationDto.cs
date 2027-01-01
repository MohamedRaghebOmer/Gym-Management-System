using System.ComponentModel.DataAnnotations;
using GYM.Application.Helpers;

namespace GYM.Application.DTOs.Authentication;

public sealed record UserRegistrationDto(
    [property: Required]
    [property: MinLength(Domain.Entities.User.Constants.UsernameMinLength)]
    [property: MaxLength(Domain.Entities.User.Constants.UsernameMaxLength)]
    string Username,
    [property: Required]
    [property: MinLength(PasswordHelper.MinimumLength)]
    [property: MaxLength(PasswordHelper.MaximumLength)]
    string Password
);