using GYM.Domain.Entities;
using GYM.Domain.Enums;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    private const string TableName = "People";

    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // FullName
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Person.FullName)}",
                    $"length(btrim(\"{nameof(Person.FullName)}\")) >= {Person.Constants.FullNameMinLength}");

                // Phone
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Person.Phone)}",
                    $"length(\"{nameof(Person.Phone)}\") >= {Person.Constants.PhoneMinLength}");

                // Gender
                var validGenderValues = string.Join(
                    ", ",
                    Enum.GetValues<Gender>()
                        .Select(value => (byte)value));

                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Person.Gender)}",
                    $"\"{nameof(Person.Gender)}\" IN ({validGenderValues})");

                // Email
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Person.Email)}",
                    $"\"{nameof(Person.Email)}\" IS NULL OR length(btrim(\"{nameof(Person.Email)}\")) > 0");

                // Address
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Person.Address)}",
                    $"\"{nameof(Person.Address)}\" IS NULL OR length(btrim(\"{nameof(Person.Address)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<Person> builder)
    {
        builder.Property(p => p.GymId)
            .IsRequired()
            .HasColumnName(nameof(Person.GymId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(p => p.FullName)
            .IsRequired()
            .HasMaxLength(Person.Constants.FullNameMaxLength)
            .HasColumnName(nameof(Person.FullName));

        builder.Property(p => p.Phone)
            .IsRequired()
            .HasMaxLength(Person.Constants.PhoneMaxLength)
            .HasColumnName(nameof(Person.Phone))
            .HasConversion(
                value => value.Value,
                value => Phone.FromDatabase(value));

        builder.Property(p => p.Email)
            .IsConcurrencyToken()
            .IsRequired(false)
            .HasMaxLength(Person.Constants.EmailMaxLength)
            .HasColumnName(nameof(Person.Email))
            .HasConversion(
                value => value!.Value,
                value => Email.FromDatabase(value));

        builder.Property(p => p.EmailVerified)
            .IsRequired()
            .HasDefaultValue(true)
            .HasSentinel(true)
            .HasColumnName(nameof(Person.EmailVerified));

        builder.Property(p => p.DateOfBirth)
            .IsRequired()
            .HasColumnType("date")
            .HasColumnName(nameof(Person.DateOfBirth))
            .HasConversion(
                value => value!.Value,
                value => DateOfBirth.FromDatabase(value));

        builder.Property(p => p.Gender)
            .IsRequired()
            .HasColumnType("smallint")
            .HasColumnName(nameof(Person.Gender))
            .HasConversion(
                value => (byte)value,
                value => (Gender)value);

        builder.Property(p => p.Address)
            .HasMaxLength(Person.Constants.AddressMaxLength)
            .HasColumnName(nameof(Person.Address));

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Person.CreatedAt));

        builder.Property(p => p.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Person.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Person> builder)
    {
        // Phone numbers must be unique within the same gym.
        builder.HasIndex(p => new { p.GymId, p.Phone })
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(Person.GymId)}_{nameof(Person.Phone)}");

        // Each non-null email must be globally unique.
        builder.HasIndex(p => p.Email)
            .IsUnique()
            .HasFilter($"\"{nameof(Person.Email)}\" IS NOT NULL")
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(Person.Email)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<Person> builder)
    {
        builder.HasOne(p => p.Gym)
            .WithMany(g => g.People)
            .HasForeignKey(p => p.GymId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}