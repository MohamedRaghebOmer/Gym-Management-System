using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Gym;

public sealed record UpdateGymDto : IUpdateDto
{
    [Required]
    [MinLength(Domain.Entities.Gym.Constants.NameMinLength, ErrorMessage = "Name is too short.")]
    [MaxLength(Domain.Entities.Gym.Constants.NameMaxLength, ErrorMessage = "Name is too long.")]
    public required string Name { get; init; }
}