using GYM.Infrastructure.Extensions;
using GYM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GYM.API.Extensions;

internal static class DatabaseExtensions
{
    public static IServiceCollection AddApiDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = ConnectionStringNormalizer
            .NormalizePostgresConnectionString(
                configuration.GetConnectionString("DefaultConnection"));

        services.AddDbContext<GymDbContext>(options =>
        {
            options.UseNpgsql(connectionString);

            options.ConfigureWarnings(w =>
                w.Ignore(RelationalEventId.MigrationsNotFound));

            options.AddInterceptors(new LoggingInterceptor());
        });

        return services;
    }

    public static async Task ApplyDatabaseMigrationsAsync(
        this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<GymDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}