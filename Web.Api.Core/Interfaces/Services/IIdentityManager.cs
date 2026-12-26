using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Core.Interfaces.Services;

/// <summary>
/// Port abstracting ASP.NET Core Identity user, role, claim, and refresh-token session management.
/// </summary>
public interface IIdentityManager
{
    /// <summary>Verifies that every requested role name exists in the identity store.</summary>
    Task<Result> ValidateRolesExistAsync(IEnumerable<string> roles, CancellationToken cancellationToken = default);

    /// <summary>Creates a new identity user and assigns the specified roles.</summary>
    Task<Result<Guid>> CreateUserAsync(
        string email,
        string password,
        IEnumerable<string> roles,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an identity user (used as compensating rollback when employee creation fails).</summary>
    Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Assigns key/value user claims to an existing identity user.</summary>
    Task<Result> AddUserClaimsAsync(
        Guid userId,
        IReadOnlyDictionary<string, string> claims,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves a lightweight summary for an identity user.</summary>
    Task<Result<IdentityUserSummary>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Authenticates a user by email and password and issues an access/refresh token pair.</summary>
    Task<Result<AuthDto>> SignInAsync(
        string email,
        string password,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a hashed refresh token, rotates it within the same token family,
    /// and revokes the entire family if replay of a previously revoked token is detected.
    /// </summary>
    Task<Result<AuthDto>> RefreshTokenAsync(
        string refreshToken,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default);

    /// <summary>Revokes the presented refresh token and its token family (sign-out).</summary>
    Task<Result> RevokeRefreshTokenAsync(
        string refreshToken,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default);
}
