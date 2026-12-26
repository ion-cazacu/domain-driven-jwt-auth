using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>Application identity user token keyed by <see cref="Guid"/>.</summary>
public sealed class AppUserToken : IdentityUserToken<Guid>;
