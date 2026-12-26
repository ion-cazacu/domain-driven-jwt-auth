using Microsoft.AspNetCore.Authorization;
using Web.Api.Core.Constants;

namespace Web.Api.Infrastructure.Auth.Authz;

/// <summary>
/// Evaluates <see cref="PermissionRequirement"/> against the caller's <c>permission</c> claims.
/// </summary>
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    /// <inheritdoc />
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims.Any(c =>
            c.Type == IdentityConstants.PermissionClaimType &&
            string.Equals(c.Value, requirement.Permission, StringComparison.Ordinal));

        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
