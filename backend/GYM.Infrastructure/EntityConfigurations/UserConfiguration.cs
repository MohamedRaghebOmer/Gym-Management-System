using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string TableName = "Users";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(
        EntityTypeBuilder<User> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // Username must contain at least the minimum required characters.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(User.Username)}",
                    $"length(btrim(\"{nameof(User.Username)}\")) >= {User.Constants.UsernameMinLength}");

                // PasswordHash must not be empty.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(User.PasswordHash)}",
                    $"length(btrim(\"{nameof(User.PasswordHash)}\")) > 0");
            });
    }

    private static void ConfigureProperties(
        EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.PersonId)
            .IsRequired()
            .HasColumnName(nameof(User.PersonId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(u => u.Username)
            .IsRequired()
            .HasConversion(
                value => value.Value,
                value => Username.FromDatabase(value))
            .HasMaxLength(User.Constants.UsernameMaxLength)
            .HasColumnName(nameof(User.Username));

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(User.Constants.PasswordHashMaxLength)
            .HasColumnName(nameof(User.PasswordHash));

        builder.Property(u => u.RoleId)
            .IsRequired()
            .HasColumnName(nameof(User.RoleId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnName(nameof(User.IsActive));

        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(User.CreatedAt));

        builder.Property(u => u.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(User.UpdatedAt));
    }

    private static void ConfigureIndexes(
        EntityTypeBuilder<User> builder)
    {
        // A person can have at most one user account.
        builder.HasIndex(u => u.PersonId)
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(User.PersonId)}");

        // Username must be globally unique.
        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(User.Username)}");

        // Optimizes retrieving users by role.
        builder.HasIndex(u => u.RoleId)
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(User.RoleId)}");
    }

    private static void ConfigureForeignKeys(
        EntityTypeBuilder<User> builder)
    {
        // Every user must belong to exactly one person.
        builder.HasOne(u => u.Person)
            .WithOne()
            .HasForeignKey<User>(u => u.PersonId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Every user must have exactly one role.
        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}