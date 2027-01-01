using GYM.Domain.Entities;
using GYM.Domain.Enums;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    private const string TableName = "Subscriptions";

    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // EndDate must be greater than StartDate.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Subscription.EndDate)}_{nameof(Subscription.StartDate)}",
                    $"\"{nameof(Subscription.EndDate)}\" > \"{nameof(Subscription.StartDate)}\"");

                // Subscription price must be greater than zero.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Subscription.Price)}",
                    $"\"{nameof(Subscription.Price)}\" > 0");

                // Status must be a defined SubscriptionStatus value.
                var validStatusValues = string.Join(
                    ", ",
                    Enum.GetValues<SubscriptionStatus>()
                        .Select(value => (byte)value));

                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Subscription.Status)}",
                    $"\"{nameof(Subscription.Status)}\" IN ({validStatusValues})");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<Subscription> builder)
    {
        builder.Property(s => s.MemberId)
            .IsRequired()
            .HasColumnName(nameof(Subscription.MemberId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(s => s.MembershipPlanId)
            .IsRequired()
            .HasColumnName(nameof(Subscription.MembershipPlanId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(s => s.StartDate)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName(nameof(Subscription.StartDate));

        builder.Property(s => s.EndDate)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName(nameof(Subscription.EndDate));

        builder.Property(s => s.Price)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasColumnName(nameof(Subscription.Price))
            .HasConversion(
                value => value.Value,
                value => Money.FromDatabase(value));

        builder.Property(s => s.Status)
            .IsRequired()
            .HasColumnType("smallint")
            .HasColumnName(nameof(Subscription.Status))
            .HasConversion(
                value => (byte)value,
                value => (SubscriptionStatus)value);

        builder.Property(s => s.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Subscription.CreatedAt));

        builder.Property(s => s.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Subscription.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Subscription> builder)
    {
        // Optimizes retrieving subscriptions by membership plan.
        builder.HasIndex(s => s.MembershipPlanId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(Subscription.MembershipPlanId)}");

        // Optimizes filtering subscriptions by status.
        builder.HasIndex(s => s.Status)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(Subscription.Status)}");

        // Optimizes retrieving a member's subscriptions by status and date range.
        builder.HasIndex(s => new
            {
                s.MemberId,
                s.Status,
                s.StartDate,
                s.EndDate
            })
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(Subscription.MemberId)}_{nameof(Subscription.Status)}_{nameof(Subscription.StartDate)}_{nameof(Subscription.EndDate)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<Subscription> builder)
    {
        // Every subscription must belong to one member.
        builder.HasOne(s => s.Member)
            .WithMany(m => m.Subscriptions)
            .HasForeignKey(s => s.MemberId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Every subscription must reference one membership plan.
        builder.HasOne(s => s.MembershipPlan)
            .WithMany(mp => mp.Subscriptions)
            .HasForeignKey(s => s.MembershipPlanId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}