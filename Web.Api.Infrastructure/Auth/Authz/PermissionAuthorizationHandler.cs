using Microsoft.AspNetCore.Authorization;
using Web.Api.Core.Constants;

namespace Web.Api.Infrastructure.Auth.Authz;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims.Any(c => 
            c.Type == IdentityConstants.PermissionClaimType && 
            c.Value == requirement.Permission);
        
        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
