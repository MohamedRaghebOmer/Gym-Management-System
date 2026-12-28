using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Payment;

public sealed record PaymentUpdateDto : IUpdateDto
{
    [MaxLength(Domain.Entities.Payment.Constants.NotesMaxLength, ErrorMessage = "Notes are too long.")]
    public string? Notes { get; init; }
}