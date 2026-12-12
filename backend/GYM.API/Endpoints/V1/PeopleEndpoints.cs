using GYM.API.Authorization.Policies;

namespace GYM.API.Endpoints.V1;

internal static class PeopleEndpoints
{
    public static IEndpointRouteBuilder MapPeopleEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("gyms/{gymId:int}/people")
            .RequireAuthorization(Policies.GymStaff);

        //group.MapGet(@"/", GetPeople);
        //group.MapGet("/{id:int}", GetPerson);

        return app;
    }
}