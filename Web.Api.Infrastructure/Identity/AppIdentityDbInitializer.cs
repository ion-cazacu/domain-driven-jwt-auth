using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Infrastructure.Identity;

public static class AppIdentityDbInitializer
{
    public static async Task SeedDataAsync(RoleManager<AppRole> roleManager, IOptions<IdentitySeedOptions> options)
    {
        await SeedRoleDataAsync(roleManager, options);
    }

    private static async Task SeedRoleDataAsync(RoleManager<AppRole> roleManager, IOptions<IdentitySeedOptions> options)
    {
        foreach (var rolePermissions in options.Value.RolesPermissions)
        {
            var roleName = rolePermissions.Name;
            var permissions = rolePermissions.Permissions;

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new AppRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var existingClaims = await roleManager.GetClaimsAsync(role);

            foreach (var permission in permissions)
            {
                if (!existingClaims.Any(c => c.Type == Core.Constants.IdentityConstants.PermissionClaimType && c.Value == permission))
                {
                    await roleManager.AddClaimAsync(role, new Claim(Core.Constants.IdentityConstants.PermissionClaimType, permission));
                }
            }
        }
    }
}
