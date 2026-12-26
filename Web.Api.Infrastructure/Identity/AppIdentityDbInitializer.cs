using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Infrastructure.Identity.Options;
using IdentityConstants = Web.Api.Core.Constants.IdentityConstants;

namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Idempotent startup initializer for identity roles, permission claims, and optional bootstrap admin account.
/// </summary>
public static class AppIdentityDbInitializer
{
    /// <summary>
    /// Seeds configured roles/permissions and optionally creates a bootstrap admin account when explicitly enabled.
    /// </summary>
    public static async Task SeedIdentityAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        await using var scope = serviceProvider.CreateAsyncScope();
        var services = scope.ServiceProvider;

        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AppIdentityDbInitializer));
        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var employeeRepository = services.GetRequiredService<IEmployeeRepository>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();
        var timeProvider = services.GetRequiredService<TimeProvider>();
        var options = services.GetRequiredService<IOptions<IdentitySeedOptions>>().Value;

        await SeedRolesAsync(roleManager, options, logger);
        await SeedBootstrapAdminAsync(
            userManager,
            employeeRepository,
            unitOfWork,
            timeProvider,
            options.BootstrapAdmin,
            logger,
            cancellationToken);
    }

    private static async Task SeedRolesAsync(
        RoleManager<AppRole> roleManager,
        IdentitySeedOptions options,
        ILogger logger)
    {
        foreach (var rolePermissions in options.RolesPermissions)
        {
            if (string.IsNullOrWhiteSpace(rolePermissions.Name))
            {
                continue;
            }

            var role = await roleManager.FindByNameAsync(rolePermissions.Name);
            if (role is null)
            {
                role = new AppRole(rolePermissions.Name);
                var createResult = await roleManager.CreateAsync(role);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create role '{rolePermissions.Name}': {errors}");
                }

                logger.LogInformation("Seeded role {RoleName}.", rolePermissions.Name);
            }

            var existingClaims = await roleManager.GetClaimsAsync(role);

            foreach (var permission in rolePermissions.Permissions.Distinct(StringComparer.Ordinal))
            {
                var exists = existingClaims.Any(c =>
                    c.Type == IdentityConstants.PermissionClaimType &&
                    string.Equals(c.Value, permission, StringComparison.Ordinal));

                if (!exists)
                {
                    var claimResult = await roleManager.AddClaimAsync(
                        role,
                        new Claim(IdentityConstants.PermissionClaimType, permission));

                    if (!claimResult.Succeeded)
                    {
                        var errors = string.Join("; ", claimResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException(
                            $"Failed to add permission '{permission}' to role '{rolePermissions.Name}': {errors}");
                    }
                }
            }
        }
    }

    private static async Task SeedBootstrapAdminAsync(
        UserManager<AppUser> userManager,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        BootstrapAdminOptions bootstrap,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        if (!bootstrap.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(bootstrap.Email) || string.IsNullOrWhiteSpace(bootstrap.Password))
        {
            throw new InvalidOperationException(
                $"{IdentitySeedOptions.SectionName}:BootstrapAdmin is enabled, so both Email and Password must be provided via environment variables or user secrets.");
        }

        var existingUser = await userManager.FindByEmailAsync(bootstrap.Email.Trim());
        if (existingUser is not null)
        {
            return;
        }

        var nameResult = PersonName.Create(bootstrap.FirstName, bootstrap.LastName);
        if (nameResult.IsFailure)
        {
            throw new InvalidOperationException($"Invalid bootstrap admin name: {nameResult.Error.Description}");
        }

        var user = new AppUser
        {
            Email = bootstrap.Email.Trim(),
            UserName = bootstrap.Email.Trim(),
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, bootstrap.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create bootstrap admin user: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(user, IdentityConstants.Roles.Admin);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to assign Admin role to bootstrap user: {errors}");
        }

        var employeeResult = Employee.Create(user.Id, nameResult.Value, timeProvider.GetUtcNow());
        if (employeeResult.IsFailure)
        {
            await userManager.DeleteAsync(user);
            throw new InvalidOperationException($"Failed to create bootstrap employee: {employeeResult.Error.Description}");
        }

        var employee = employeeResult.Value;
        employeeRepository.Add(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var claims = new[]
        {
            new Claim(IdentityConstants.Claims.EmployeeId, employee.Id.ToString()),
            new Claim(IdentityConstants.Claims.UserId, user.Id.ToString())
        };

        var claimsResult = await userManager.AddClaimsAsync(user, claims);
        if (!claimsResult.Succeeded)
        {
            employeeRepository.Delete(employee);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await userManager.DeleteAsync(user);
            var errors = string.Join("; ", claimsResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to assign claims to bootstrap admin: {errors}");
        }

        logger.LogWarning("Bootstrap admin account {Email} was created because IdentitySeed:BootstrapAdmin:Enabled is true.", user.Email);
    }
}
