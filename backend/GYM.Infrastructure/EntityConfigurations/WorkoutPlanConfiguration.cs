using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

public sealed class WorkoutPlanConfiguration : IEntityTypeConfiguration<WorkoutPlan>
{
    private const string TableName = "WorkoutPlans";

    public void Configure(EntityTypeBuilder<WorkoutPlan> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<WorkoutPlan> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // Name must not be empty or contain only whitespace.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlan.Name)}",
                    $"length(btrim(\"{nameof(WorkoutPlan.Name)}\")) > 0");

                // EndDate must be NULL or greater than StartDate.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlan.EndDate)}_{nameof(WorkoutPlan.StartDate)}",
                    $"\"{nameof(WorkoutPlan.EndDate)}\" IS NULL OR \"{nameof(WorkoutPlan.EndDate)}\" > \"{nameof(WorkoutPlan.StartDate)}\"");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<WorkoutPlan> builder)
    {
        builder.Property(p => p.GymId)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlan.GymId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(p => p.MemberId)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlan.MemberId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(p => p.TrainerId)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlan.TrainerId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(WorkoutPlan.Constants.NameMaxLength)
            .HasColumnName(nameof(WorkoutPlan.Name));

        builder.Property(p => p.Description)
            .HasMaxLength(WorkoutPlan.Constants.DescriptionMaxLength)
            .HasColumnName(nameof(WorkoutPlan.Description));

        builder.Property(p => p.StartDate)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName(nameof(WorkoutPlan.StartDate));

        builder.Property(p => p.EndDate)
            .HasColumnType("date")
            .HasColumnName(nameof(WorkoutPlan.EndDate));

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlan.IsActive));

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(WorkoutPlan.CreatedAt));

        builder.Property(p => p.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(WorkoutPlan.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<WorkoutPlan> builder)
    {
        // Optimizes retrieving workout plans by gym.
        builder.HasIndex(p => p.GymId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(WorkoutPlan.GymId)}");

        // Optimizes retrieving workout plans by member.
        builder.HasIndex(p => p.MemberId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(WorkoutPlan.MemberId)}");

        // Optimizes retrieving workout plans by trainer.
        builder.HasIndex(p => p.TrainerId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(WorkoutPlan.TrainerId)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<WorkoutPlan> builder)
    {
        // Every workout plan must belong to one gym.
        builder.HasOne(p => p.Gym)
            .WithMany(g => g.WorkoutPlans)
            .HasForeignKey(p => p.GymId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Every workout plan must belong to one member.
        builder.HasOne(p => p.Member)
            .WithMany(m => m.WorkoutPlans)
            .HasForeignKey(p => p.MemberId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Every workout plan must be assigned to one trainer.
        builder.HasOne(p => p.Trainer)
            .WithMany(t => t.WorkoutPlans)
            .HasForeignKey(p => p.TrainerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}