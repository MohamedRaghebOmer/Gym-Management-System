using GYM.Domain.Enums;
using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Entities;

public sealed class Payment : Entity
{
    private Payment(
        Id subscriptionId,
        Money amount,
        PaymentMethod paymentMethod,
        DateTimeOffset paymentDate,
        string? notes)
    {
        SubscriptionId = subscriptionId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        PaymentDate = paymentDate;
        Notes = notes;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Payment()
    {
    } // For EF Core

    public Id SubscriptionId { get; private set; } = default!;
    public Money Amount { get; private set; } = default!;
    public PaymentMethod PaymentMethod { get; private set; }
    public DateTimeOffset PaymentDate { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }

    public Subscription? Subscription { get; private set; }

    public static Result<Payment> Create(
        Id subscriptionId,
        Money amount,
        PaymentMethod paymentMethod,
        DateTimeOffset paymentDate,
        string? notes)
    {
        notes = NormalizeOptionalString(notes);
        paymentDate = paymentDate.ToUniversalTime();

        var result = Validate(paymentMethod, paymentDate, notes);

        if (result.IsFailure)
            return Result.Failure<Payment>(result.Error);

        return new Payment(
            subscriptionId,
            amount,
            paymentMethod,
            paymentDate,
            notes);
    }

    public Result Update(string? notes)
    {
        notes = NormalizeOptionalString(notes);

        if (notes is not null && notes.Length > Constants.NotesMaxLength)
            return Result.Failure(DomainErrors.Entities.Payment.Notes.TooLong);

        Notes = notes;

        return Result.Success();
    }

    private static string? NormalizeOptionalString(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static Result Validate(
        PaymentMethod paymentMethod,
        DateTimeOffset paymentDate,
        string? notes)
    {
        List<Error> errors = [];

        if (!Enum.IsDefined(paymentMethod))
            errors.Add(DomainErrors.Entities.Payment.PaymentMethod.Invalid);

        if (paymentDate == default)
            errors.Add(DomainErrors.Entities.Payment.PaymentDate.Required);

        if (paymentDate > DateTimeOffset.UtcNow)
            errors.Add(DomainErrors.Entities.Payment.PaymentDate.InTheFuture);

        if (notes is not null && notes.Length > Constants.NotesMaxLength)
            errors.Add(DomainErrors.Entities.Payment.Notes.TooLong);

        if (errors.Count > 0)
            return Result.Failure(new ValidationErrors(errors.ToArray()));

        return Result.Success();
    }

    public static class Constants
    {
        public const int NotesMaxLength = 500;
    }
}