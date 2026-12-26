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
        var builder = WebApplication.CreateBuilder(args);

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
}