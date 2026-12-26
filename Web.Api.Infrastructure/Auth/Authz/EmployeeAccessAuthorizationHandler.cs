using Microsoft.AspNetCore.Authorization;
using Web.Api.Core.Constants;
using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Infrastructure.Auth.Authz;

/// <summary>
/// Resource-based requirement authorizing access to an <see cref="EmployeeId"/> either for the
/// owning employee or for callers holding <see cref="IdentityConstants.Permissions.Employees.View"/>.
/// </summary>
public sealed class EmployeeAccessRequirement : IAuthorizationRequirement;

/// <summary>
/// Evaluates <see cref="EmployeeAccessRequirement"/> against the target <see cref="EmployeeId"/>.
/// </summary>
public sealed class EmployeeAccessAuthorizationHandler
    : AuthorizationHandler<EmployeeAccessRequirement, EmployeeId>
{
    /// <inheritdoc />
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        EmployeeAccessRequirement requirement,
        EmployeeId resource)
    {
        if (context.User.Identity?.IsAuthenticated != true || resource.IsEmpty)
        {
            return Task.CompletedTask;
        }

        var hasViewPermission = context.User.Claims.Any(c =>
            c.Type == IdentityConstants.PermissionClaimType &&
            string.Equals(c.Value, IdentityConstants.Permissions.Employees.View, StringComparison.Ordinal));

        if (hasViewPermission)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var employeeIdClaim = context.User.FindFirst(IdentityConstants.Claims.EmployeeId)?.Value;
        if (Guid.TryParse(employeeIdClaim, out var callerEmployeeId) && callerEmployeeId == resource.Value)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
