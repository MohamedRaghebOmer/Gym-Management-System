using GYM.API.Extensions;

namespace GYM.API;

/// <summary>
///     The main entry point for the GYM.API application.
/// </summary>
public class Program
{
    /// <summary>
    ///     The main method that configures and runs the GYM.API application.
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public static async Task Main(string[] args)
    {
        LoadEnvironmentFile();

        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") is null &&
            Environment.GetEnvironmentVariable("ASPNETCORE__ENVIRONMENT") is { } environment)
        {
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", environment);
        }

        var builder = WebApplication.CreateBuilder(args);
        AddJwtConfigurationAliases(builder.Configuration);

        builder.ConfigureSerilog();

        builder.Services.AddApiServices(
            builder.Configuration,
            builder.Environment);

        var app = builder.Build();

        await app.ApplyDatabaseMigrationsAsync();

        app.UseApiPipeline();

        app.MapApiEndpoints();

        app.MapHealthChecks("/health");

        await app.RunAsync();
    }

    private static void LoadEnvironmentFile()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory);
             directory is not null;
             directory = directory.Parent)
        {
            var environmentFile = Path.Combine(directory.FullName, ".env");
            if (File.Exists(environmentFile))
            {
                DotNetEnv.Env.Load(environmentFile);
                return;
            }
        }
    }

    private static void AddJwtConfigurationAliases(
        ConfigurationManager configuration)
    {
        var aliases = new Dictionary<string, string?>();

        AddAlias("Jwt:KeyId", "JWT:KEY_ID");
        AddAlias("Jwt:AccessTokenMinutes", "JWT:ACCESS_TOKEN_MINUTES");
        AddAlias("Jwt:RefreshTokenDays", "JWT:REFRESH_TOKEN_DAYS");

        if (aliases.Count > 0)
            configuration.AddInMemoryCollection(aliases);

        void AddAlias(string configurationKey, string environmentKey)
        {
            if (configuration[configurationKey] is null &&
                configuration[environmentKey] is { } value)
            {
                aliases[configurationKey] = value;
            }
        }
    }
}