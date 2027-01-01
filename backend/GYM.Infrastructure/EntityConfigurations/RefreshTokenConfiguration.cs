using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM.Infrastructure.EntityConfigurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    private const string TableName = "RefreshTokens";

    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ConfigurePrimaryKey();

        ConfigureCheckConstraints(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureForeignKeys(builder);
    }

    private static void ConfigureCheckConstraints(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable(
            TableName,
            table =>
            {
                // TokenHash must not be empty.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(RefreshToken.TokenHash)}",
                    $"length(btrim(\"{nameof(RefreshToken.TokenHash)}\")) > 0");

                // ReplacedByTokenHash is optional but cannot be empty.
                table.HasCheckConstraint(
                    $"CK_{TableName}_{nameof(RefreshToken.ReplacedByTokenHash)}",
                    $"\"{nameof(RefreshToken.ReplacedByTokenHash)}\" IS NULL OR length(btrim(\"{nameof(RefreshToken.ReplacedByTokenHash)}\")) > 0");
            });
    }

    private static void ConfigureProperties(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(rt => rt.UserId)
            .IsRequired()
            .HasColumnName(nameof(RefreshToken.UserId))
            .HasConversion(
                value => value.Value,
                value => Id.FromDatabase(value));

        builder.Property(rt => rt.TokenHash)
            .IsRequired()
            .HasMaxLength(RefreshToken.Constants.TokenHashMaxLength)
            .HasColumnName(nameof(RefreshToken.TokenHash));

        builder.Property(rt => rt.ReplacedByTokenHash)
            .HasMaxLength(RefreshToken.Constants.ReplacedByTokenHashMaxLength)
            .HasColumnName(nameof(RefreshToken.ReplacedByTokenHash));

        builder.Property(rt => rt.ExpiresAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(RefreshToken.ExpiresAt));

        builder.Property(rt => rt.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(RefreshToken.CreatedAt));

        builder.Property(rt => rt.RevokedAt)
            .HasColumnType("timestamp with time zone")
            .HasColumnName(nameof(RefreshToken.RevokedAt));

        builder.Property(rt => rt.IsRevoked)
            .IsRequired()
            .HasColumnName(nameof(RefreshToken.IsRevoked));

        builder.Property(rt => rt.RememberMe)
            .IsRequired()
            .HasDefaultValue(true)
            .HasSentinel(true)
            .HasColumnName(nameof(RefreshToken.RememberMe));

        builder.Property(rt => rt.Version)
            .IsRequired()
            .HasColumnType("uuid")
            .ValueGeneratedNever()
            .IsConcurrencyToken();
    }

    private static void ConfigureIndexes(EntityTypeBuilder<RefreshToken> builder)
    {
        // Every token hash must be unique.
        builder.HasIndex(rt => rt.TokenHash)
            .IsUnique()
            .HasDatabaseName(
                $"UX_{TableName}_{nameof(RefreshToken.TokenHash)}");

        // Optimizes retrieving tokens by user and revocation status.
        builder.HasIndex(rt => new { rt.UserId, rt.IsRevoked })
            .HasDatabaseName(
                $"IX_{TableName}_{nameof(RefreshToken.UserId)}_{nameof(RefreshToken.IsRevoked)}");
    }

    private static void ConfigureForeignKeys(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}