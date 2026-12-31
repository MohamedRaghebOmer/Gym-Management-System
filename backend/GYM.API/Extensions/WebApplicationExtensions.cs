using Serilog;

namespace GYM.API.Extensions;

internal static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(
        this WebApplication app)
    {
        app.UseForwardedHeaders();

        app.UseSerilogRequestLogging();

        app.UseExceptionHandler();

        app.UseHttpsRedirection();

        app.UseResponseCompression();

        app.UseCors("GymClient");

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseRateLimiter();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "GYM API V1");
                options.RoutePrefix = "swagger";
                options.DocumentTitle = "GYM API Documentation";
                options.DisplayRequestDuration();
                options.EnableDeepLinking();
                options.EnableFilter();
                options.ShowExtensions();
            });
        }

        return app;
    }
}