using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.RefreshToken;

public sealed record CreateRefreshTokenDto : ICreateDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive integer.")]
    public required int UserId { get; init; }

    [Required]
    [MaxLength(Domain.Entities.RefreshToken.Constants.TokenHashMaxLength, ErrorMessage = "TokenHash is too long.")]
    public required string TokenHash { get; init; }

    [Required]
    [DataType(DataType.DateTime, ErrorMessage = "ExpiresAt must be a valid date time.")]
    public required DateTime ExpiresAt { get; init; }
}