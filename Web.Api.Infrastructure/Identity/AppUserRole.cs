using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>Application identity user-role join entity keyed by <see cref="Guid"/>.</summary>
public sealed class AppUserRole : IdentityUserRole<Guid>;
