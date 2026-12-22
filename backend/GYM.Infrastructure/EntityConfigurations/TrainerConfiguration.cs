using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    private const string TableName = "Trainers";

    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<Trainer> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // Specialization must be NULL or contain non-whitespace characters.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Trainer.Specialization)}",
                    $"\"{nameof(Trainer.Specialization)}\" IS NULL OR length(btrim(\"{nameof(Trainer.Specialization)}\")) > 0");

                // Notes must be NULL or contain non-whitespace characters.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Trainer.Notes)}",
                    $"\"{nameof(Trainer.Notes)}\" IS NULL OR length(btrim(\"{nameof(Trainer.Notes)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(t => t.PersonId)
            .IsRequired()
            .HasColumnName(nameof(Trainer.PersonId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(t => t.Specialization)
            .HasMaxLength(Trainer.Constants.SpecializationMaxLength)
            .HasColumnName(nameof(Trainer.Specialization));

        builder.Property(t => t.HireDate)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName(nameof(Trainer.HireDate));

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName(nameof(Trainer.IsActive));

        builder.Property(t => t.Notes)
            .HasMaxLength(Trainer.Constants.NotesMaxLength)
            .HasColumnName(nameof(Trainer.Notes));

        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Trainer.CreatedAt));

        builder.Property(t => t.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Trainer.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Trainer> builder)
    {
        // Each person can have at most one trainer record.
        builder.HasIndex(t => t.PersonId)
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(Trainer.PersonId)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<Trainer> builder)
    {
        builder.HasOne(t => t.Person)
            .WithOne(p => p.Trainer)
            .HasForeignKey<Trainer>(t => t.PersonId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}