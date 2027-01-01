using GYM.Domain.Entities;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    private const string TableName = "Roles";

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureSeedData(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // Name
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Role.Name)}",
                    $"length(btrim(\"{nameof(Role.Name)}\")) >= {Role.Constants.NameMinLength}");

                // Description
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(Role.Description)}",
                    $"\"{nameof(Role.Description)}\" IS NULL OR length(btrim(\"{nameof(Role.Description)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<Role> builder)
    {
        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(Role.Constants.NameMaxLength)
            .HasColumnName(nameof(Role.Name));

        builder.Property(r => r.Description)
            .HasMaxLength(Role.Constants.DescriptionMaxLength)
            .HasColumnName(nameof(Role.Description));

        builder.Property(r => r.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Role.CreatedAt));

        builder.Property(r => r.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(Role.UpdatedAt));
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Role> builder)
    {
        builder.HasIndex(r => r.Name)
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(Role.Name)}");
    }

    private static void ConfigureSeedData(EntityTypeBuilder<Role> builder)
    {
        builder.HasData(Role.SeedData());
    }
}