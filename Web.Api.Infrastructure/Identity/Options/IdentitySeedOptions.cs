namespace Web.Api.Infrastructure.Identity.Options;

/// <summary>
/// Configuration controlling role/permission seeding and optional bootstrap admin creation.
/// </summary>
public sealed class IdentitySeedOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "IdentitySeed";

    /// <summary>Role-to-permission mappings seeded idempotently on startup.</summary>
    public List<RolePermissions> RolesPermissions { get; set; } = [];

    /// <summary>
    /// Opt-in bootstrap administrator configuration. Disabled by default and never ships a default password.
    /// </summary>
    public BootstrapAdminOptions BootstrapAdmin { get; set; } = new();
}

/// <summary>
/// Maps a role name to its seeded permission identifiers.
/// </summary>
public sealed class RolePermissions
{
    /// <summary>Role name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Permission identifiers granted to this role.</summary>
    public List<string> Permissions { get; set; } = [];
}

/// <summary>
/// Opt-in bootstrap administrator user configuration for local/dev evaluation.
/// Disabled by default; when enabled, <see cref="Email"/> and <see cref="Password"/>
/// must be supplied through environment variables or user secrets.
/// </summary>
public sealed class BootstrapAdminOptions
{
    /// <summary>Enables creation of the initial administrator account when <see langword="true"/>.</summary>
    public bool Enabled { get; set; }

    /// <summary>Email address of the bootstrap admin account.</summary>
    public string? Email { get; set; }

    /// <summary>Password supplied exclusively via environment variables or user secrets.</summary>
    public string? Password { get; set; }

    /// <summary>First name for the linked employee record.</summary>
    public string FirstName { get; set; } = "System";

    /// <summary>Last name for the linked employee record.</summary>
    public string LastName { get; set; } = "Administrator";
}
