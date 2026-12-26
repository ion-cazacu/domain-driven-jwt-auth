using Microsoft.AspNetCore.Identity;

namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Application identity user owning hashed refresh token sessions.
/// </summary>
public sealed class AppUser : IdentityUser<Guid>
{
    private readonly List<RefreshToken> _refreshTokens = [];

    /// <summary>Gets the user's persisted refresh token records.</summary>
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
}
