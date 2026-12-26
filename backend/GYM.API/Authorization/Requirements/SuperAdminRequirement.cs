using Microsoft.AspNetCore.Authorization;

namespace GYM.API.Authorization.Requirements;

/// <summary>
///     Represents a requirement for super admin authorization.
/// </summary>
public sealed class SuperAdminRequirement : IAuthorizationRequirement
{
}