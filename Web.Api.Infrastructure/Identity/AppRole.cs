using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>Application identity role keyed by <see cref="Guid"/>.</summary>
public sealed class AppRole : IdentityRole<Guid>
{
    /// <summary>Initializes a new empty <see cref="AppRole"/> instance.</summary>
    public AppRole()
    {
    }

    /// <summary>Initializes a new <see cref="AppRole"/> with the specified name.</summary>
    public AppRole(string roleName)
        : base(roleName)
    {
    }
}
