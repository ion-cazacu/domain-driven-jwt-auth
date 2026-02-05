using Microsoft.AspNetCore.Identity;
using Web.Api.Core.Domain.Identity;
using Web.Api.Infrastructure.Data;

namespace Web.Api.Infrastructure.Identity;

public static class AppIdentityDbInitializer
{
    public static async Task SeedDataAsync(AppDbContext appDbContext, RoleManager<AppRole> roleManager)
    {
        await SeedRoleDataAsync(appDbContext, roleManager);
    }

    private static async Task SeedRoleDataAsync(AppDbContext appDbContext, RoleManager<AppRole> roleManager)
    {
        string[] roles = ["Admin"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new AppRole(role));
            }
        }
    }
}
