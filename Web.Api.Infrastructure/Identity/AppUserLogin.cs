using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>Application identity user login keyed by <see cref="Guid"/>.</summary>
public sealed class AppUserLogin : IdentityUserLogin<Guid>;
