using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class WorkoutPlanExerciseConfiguration : IEntityTypeConfiguration<WorkoutPlanExercise>
{
    private const string TableName = "WorkoutPlanExercises";

    public void Configure(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // Sets must be greater than zero.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlanExercise.Sets)}",
                    $"\"{nameof(WorkoutPlanExercise.Sets)}\" > 0");

                // Reps must be NULL or greater than zero.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlanExercise.Reps)}",
                    $"\"{nameof(WorkoutPlanExercise.Reps)}\" IS NULL OR \"{nameof(WorkoutPlanExercise.Reps)}\" > 0");

                // Weight must be NULL or greater than or equal to zero.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlanExercise.Weight)}",
                    $"\"{nameof(WorkoutPlanExercise.Weight)}\" IS NULL OR \"{nameof(WorkoutPlanExercise.Weight)}\" >= 0");

                // RestSeconds must be NULL or greater than or equal to zero.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlanExercise.RestSeconds)}",
                    $"\"{nameof(WorkoutPlanExercise.RestSeconds)}\" IS NULL OR \"{nameof(WorkoutPlanExercise.RestSeconds)}\" >= 0");

                // Notes must be NULL or contain non-whitespace characters.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(WorkoutPlanExercise.Notes)}",
                    $"\"{nameof(WorkoutPlanExercise.Notes)}\" IS NULL OR length(btrim(\"{nameof(WorkoutPlanExercise.Notes)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        builder.Property(wpe => wpe.WorkoutPlanId)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlanExercise.WorkoutPlanId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(wpe => wpe.ExerciseId)
            .IsRequired()
            .HasColumnName(nameof(WorkoutPlanExercise.ExerciseId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(wpe => wpe.Sets)
            .IsRequired()
            .HasColumnType("smallint")
            .HasColumnName(nameof(WorkoutPlanExercise.Sets));

        builder.Property(wpe => wpe.Reps)
            .HasColumnType("smallint")
            .HasColumnName(nameof(WorkoutPlanExercise.Reps));

        builder.Property(wpe => wpe.Weight)
            .HasPrecision(6, 2)
            .HasColumnType("numeric(6,2)")
            .HasColumnName(nameof(WorkoutPlanExercise.Weight));

        builder.Property(wpe => wpe.RestSeconds)
            .HasColumnType("smallint")
            .HasColumnName(nameof(WorkoutPlanExercise.RestSeconds));

        builder.Property(wpe => wpe.DisplayOrder)
            .IsRequired()
            .HasColumnType("smallint")
            .HasColumnName(nameof(WorkoutPlanExercise.DisplayOrder));

        builder.Property(wpe => wpe.Notes)
            .HasMaxLength(WorkoutPlanExercise.Constants.NotesMaxLength)
            .HasColumnName(nameof(WorkoutPlanExercise.Notes));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        // An exercise can appear only once in the same workout plan.
        builder.HasIndex(wpe => new
            {
                wpe.WorkoutPlanId,
                wpe.ExerciseId
            })
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(WorkoutPlanExercise.WorkoutPlanId)}_{nameof(WorkoutPlanExercise.ExerciseId)}");

        // Optimizes retrieving workout plans that use a specific exercise.
        builder.HasIndex(wpe => wpe.ExerciseId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(WorkoutPlanExercise.ExerciseId)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        // Deleting a workout plan should delete its exercise assignments.
        builder.HasOne(wpe => wpe.WorkoutPlan)
            .WithMany(wp => wp.WorkoutPlanExercises)
            .HasForeignKey(wpe => wpe.WorkoutPlanId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // An exercise cannot be deleted while referenced by workout plans.
        builder.HasOne(wpe => wpe.Exercise)
            .WithMany(e => e.WorkoutPlanExercises)
            .HasForeignKey(wpe => wpe.ExerciseId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}