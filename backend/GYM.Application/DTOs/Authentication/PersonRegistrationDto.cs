using System.ComponentModel.DataAnnotations;
using GYM.Domain.Enums;

namespace GYM.Application.DTOs.Authentication;

public sealed record PersonRegistrationDto(
    [property: Required]
    [property: MinLength(Domain.Entities.Person.Constants.FullNameMinLength)]
    [property: MaxLength(Domain.Entities.Person.Constants.FullNameMaxLength)]
    string FullName,
    [property: Required]
    [property: Phone]
    [property: MinLength(Domain.Entities.Person.Constants.PhoneMinLength)]
    [property: MaxLength(Domain.Entities.Person.Constants.PhoneMaxLength)]
    string Phone,
    [property: Required]
    [property: EmailAddress]
    [property: MaxLength(Domain.Entities.Person.Constants.EmailMaxLength)]
    string Email,
    [property: Required] DateOnly DateOfBirth,
    [property: Required]
    [property: EnumDataType(typeof(Gender))]
    Gender Gender,
    [property: MaxLength(Domain.Entities.Person.Constants.AddressMaxLength)]
    string? Address
);