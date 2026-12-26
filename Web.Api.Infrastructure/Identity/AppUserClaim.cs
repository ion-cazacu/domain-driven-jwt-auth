using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>Application identity user claim keyed by <see cref="Guid"/>.</summary>
public sealed class AppUserClaim : IdentityUserClaim<Guid>;
