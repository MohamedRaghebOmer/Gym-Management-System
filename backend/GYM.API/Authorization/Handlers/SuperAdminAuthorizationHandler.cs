using GYM.API.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace GYM.API.Authorization.Handlers;

/// <summary>
///     Authorization handler for the SuperAdmin requirement.
/// </summary>
public sealed class SuperAdminAuthorizationHandler : AuthorizationHandler<SuperAdminRequirement>
{
    /// <summary>
    ///     Handles the authorization requirement for SuperAdmin role.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="requirement"></param>
    /// <returns></returns>
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        SuperAdminRequirement requirement)
    {
        if (!context.User.IsInRole("SuperAdmin")) return Task.CompletedTask;

        if (context.Resource is not HttpContext httpContext) return Task.CompletedTask;

        context.Succeed(requirement);

        return Task.CompletedTask;
    }
}