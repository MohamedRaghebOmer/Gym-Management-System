using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    private const string TableName = "Exercises";

    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Exercise.Name)}",
                    $"length(btrim(\"{nameof(Exercise.Name)}\")) > 0");

                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Exercise.MuscleGroup)}",
                    $"length(btrim(\"{nameof(Exercise.MuscleGroup)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<Exercise> builder)
    {
        builder.Property(e => e.GymId)
            .IsRequired()
            .HasColumnName(nameof(Exercise.GymId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(Exercise.Constants.NameMaxLength)
            .HasColumnName(nameof(Exercise.Name));

        builder.Property(e => e.MuscleGroup)
            .IsRequired()
            .HasMaxLength(Exercise.Constants.MuscleGroupMaxLength)
            .HasColumnName(nameof(Exercise.MuscleGroup));

        builder.Property(e => e.Description)
            .HasMaxLength(Exercise.Constants.DescriptionMaxLength)
            .HasColumnName(nameof(Exercise.Description));

        builder.Property(e => e.Instructions)
            .HasMaxLength(Exercise.Constants.InstructionsMaxLength)
            .HasColumnName(nameof(Exercise.Instructions));

        builder.Property(e => e.VideoUrl)
            .HasMaxLength(Exercise.Constants.VideoUrlMaxLength)
            .HasColumnName(nameof(Exercise.VideoUrl));

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName(nameof(Exercise.IsActive));

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Exercise.CreatedAt));

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Exercise.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Exercise> builder)
    {
        // Each gym can have its own exercise names.
        builder.HasIndex(e => new { e.GymId, e.Name })
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(Exercise.GymId)}_{nameof(Exercise.Name)}");

        // Optimizes retrieving active/inactive exercises within a gym.
        builder.HasIndex(e => new { e.GymId, e.IsActive })
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(Exercise.GymId)}_{nameof(Exercise.IsActive)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasOne(e => e.Gym)
            .WithMany(g => g.Exercises)
            .HasForeignKey(e => e.GymId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}