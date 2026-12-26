using Microsoft.AspNetCore.Authorization;

namespace Web.Api.Infrastructure.Auth.Authz;

/// <summary>
/// Authorization requirement representing a named permission claim.
/// </summary>
public sealed class PermissionRequirement : IAuthorizationRequirement
{
    /// <summary>Required permission identifier.</summary>
    public string Permission { get; }

    /// <summary>Initializes a new instance of <see cref="PermissionRequirement"/>.</summary>
    public PermissionRequirement(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        Permission = permission;
    }
}
