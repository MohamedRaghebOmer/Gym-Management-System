using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Role;

public sealed record CreateRoleDto : ICreateDto
{
    [Required]
    [MinLength(Domain.Entities.Role.Constants.NameMinLength, ErrorMessage = "Name is too short.")]
    [MaxLength(Domain.Entities.Role.Constants.NameMaxLength, ErrorMessage = "Name is too long.")]
    public required string Name { get; init; }

    [MaxLength(Domain.Entities.Role.Constants.DescriptionMaxLength, ErrorMessage = "Description is too long.")]
    public string? Description { get; init; }
}