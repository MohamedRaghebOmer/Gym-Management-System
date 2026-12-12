using Asp.Versioning;
using GYM.API.Endpoints.V1;

namespace GYM.API.Extensions;

internal static class EndpointExtensions
{
    public static WebApplication MapApiEndpoints(
        this WebApplication app)
    {
        // Base API group with versioning support.
        var api = app.NewVersionedApi("GYM");

        // =========== v1 ===========
        var v1 = api
            .MapGroup("/api/v{version:apiVersion}")
            .HasApiVersion(new ApiVersion(1, 0));

        v1.MapVersion1Endpoints();

        return app;
    }

    private static void MapVersion1Endpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPeopleEndpoints()
            .MapAuthEndpoints();
    }
}