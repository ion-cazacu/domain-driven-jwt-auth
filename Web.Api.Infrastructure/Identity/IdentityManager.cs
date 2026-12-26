using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Infrastructure.Auth;
using Web.Api.Infrastructure.Interfaces;
using IdentityConstants = Web.Api.Core.Constants.IdentityConstants;

namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Implements <see cref="IIdentityManager"/> on top of ASP.NET Core Identity with
/// hashed refresh token storage, rotation, and token-family reuse detection.
/// </summary>
public sealed class IdentityManager : IIdentityManager
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly AppIdentityDbContext _identityDbContext;
    private readonly IJwtFactory _jwtFactory;
    private readonly ITokenFactory _tokenFactory;
    private readonly AuthOptions _authOptions;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<IdentityManager> _logger;

    /// <summary>Initializes a new instance of <see cref="IdentityManager"/>.</summary>
    public IdentityManager(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        AppIdentityDbContext identityDbContext,
        IJwtFactory jwtFactory,
        ITokenFactory tokenFactory,
        IOptions<AuthOptions> authOptions,
        TimeProvider timeProvider,
        ILogger<IdentityManager> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _identityDbContext = identityDbContext;
        _jwtFactory = jwtFactory;
        _tokenFactory = tokenFactory;
        _authOptions = authOptions.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result> ValidateRolesExistAsync(
        IEnumerable<string> roles,
        CancellationToken cancellationToken = default)
    {
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                return Error.Validation("identity.invalid_role", $"Role '{role}' does not exist.");
            }
        }

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> CreateUserAsync(
        string email,
        string password,
        IEnumerable<string> roles,
        CancellationToken cancellationToken = default)
    {
        var user = new AppUser
        {
            Email = email,
            UserName = email
        };

        var userResult = await _userManager.CreateAsync(user, password);
        if (!userResult.Succeeded)
        {
            return MapIdentityError(userResult.Errors, "identity.create_user_failed");
        }

        var rolesResult = await _userManager.AddToRolesAsync(user, roles);
        if (!rolesResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return MapIdentityError(rolesResult.Errors, "identity.assign_roles_failed");
        }

        return user.Id;
    }

    /// <inheritdoc />
    public async Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Result.Success();
        }

        var deleteResult = await _userManager.DeleteAsync(user);
        return deleteResult.Succeeded
            ? Result.Success()
            : MapIdentityError(deleteResult.Errors, "identity.delete_user_failed");
    }

    /// <inheritdoc />
    public async Task<Result> AddUserClaimsAsync(
        Guid userId,
        IReadOnlyDictionary<string, string> claims,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Error.NotFound("identity.user_not_found", "User was not found.");
        }

        var identityClaims = claims.Select(kvp => new Claim(kvp.Key, kvp.Value));
        var identityResult = await _userManager.AddClaimsAsync(user, identityClaims);

        return identityResult.Succeeded
            ? Result.Success()
            : MapIdentityError(identityResult.Errors, "identity.add_claims_failed");
    }

    /// <inheritdoc />
    public async Task<Result<IdentityUserSummary>> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Error.NotFound("identity.user_not_found", "User was not found.");
        }

        return new IdentityUserSummary(
            user.Id,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty);
    }

    /// <inheritdoc />
    public async Task<Result<AuthDto>> SignInAsync(
        string email,
        string password,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Error.Unauthorized("auth.invalid_credentials", "Invalid email or password.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            _logger.LogWarning("Sign-in blocked for locked-out user {UserId}.", user.Id);
            return Error.Unauthorized("auth.account_locked", "Account is temporarily locked. Please try again later.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
        {
            if (_userManager.SupportsUserLockout)
            {
                await _userManager.AccessFailedAsync(user);
            }

            return Error.Unauthorized("auth.invalid_credentials", "Invalid email or password.");
        }

        if (_userManager.SupportsUserLockout)
        {
            await _userManager.ResetAccessFailedCountAsync(user);
        }

        var now = _timeProvider.GetUtcNow();
        var accessToken = await IssueAccessTokenAsync(user);
        var rawRefreshToken = _tokenFactory.GenerateToken();
        var tokenHash = _tokenFactory.HashToken(rawRefreshToken);
        var expiresAt = now.AddDays(_authOptions.RefreshTokenDays);

        var refreshToken = new RefreshToken(
            user.Id,
            familyId: Guid.CreateVersion7(),
            tokenHash: tokenHash,
            createdAtUtc: now,
            expiresAtUtc: expiresAt,
            createdByIp: NormalizeIp(remoteIpAddress));

        _identityDbContext.RefreshTokens.Add(refreshToken);
        await PruneExpiredTokensAsync(user.Id, now, cancellationToken);
        await _identityDbContext.SaveChangesAsync(cancellationToken);

        return new AuthDto(accessToken, rawRefreshToken, expiresAt);
    }

    /// <inheritdoc />
    public async Task<Result<AuthDto>> RefreshTokenAsync(
        string refreshToken,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow();
        var tokenHash = _tokenFactory.HashToken(refreshToken);
        var normalizedIp = NormalizeIp(remoteIpAddress);

        var storedToken = await _identityDbContext.RefreshTokens
            .Include(rt => rt.User)
            .SingleOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return Error.Unauthorized("auth.invalid_refresh_token", "Invalid or expired refresh token.");
        }

        if (storedToken.IsRevoked)
        {
            _logger.LogWarning(
                "Refresh token reuse detected for user {UserId}, family {FamilyId}. Revoking token family.",
                storedToken.UserId,
                storedToken.FamilyId);

            await RevokeFamilyAsync(storedToken.FamilyId, now, normalizedIp, "Refresh token reuse detected.", cancellationToken);
            await _identityDbContext.SaveChangesAsync(cancellationToken);

            return Error.Unauthorized("auth.refresh_token_reused", "Invalid or expired refresh token.");
        }

        if (storedToken.IsExpired(now))
        {
            return Error.Unauthorized("auth.invalid_refresh_token", "Invalid or expired refresh token.");
        }

        if (await _userManager.IsLockedOutAsync(storedToken.User))
        {
            return Error.Unauthorized("auth.account_locked", "Account is temporarily locked. Please try again later.");
        }

        var newRawRefreshToken = _tokenFactory.GenerateToken();
        var newTokenHash = _tokenFactory.HashToken(newRawRefreshToken);
        var newExpiresAt = now.AddDays(_authOptions.RefreshTokenDays);

        storedToken.Revoke(now, normalizedIp, "Rotated", newTokenHash);

        var replacement = new RefreshToken(
            storedToken.UserId,
            storedToken.FamilyId,
            newTokenHash,
            now,
            newExpiresAt,
            normalizedIp);

        _identityDbContext.RefreshTokens.Add(replacement);
        await _identityDbContext.SaveChangesAsync(cancellationToken);

        var accessToken = await IssueAccessTokenAsync(storedToken.User);
        return new AuthDto(accessToken, newRawRefreshToken, newExpiresAt);
    }

    /// <inheritdoc />
    public async Task<Result> RevokeRefreshTokenAsync(
        string refreshToken,
        string? remoteIpAddress,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenFactory.HashToken(refreshToken);
        var storedToken = await _identityDbContext.RefreshTokens
            .SingleOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return Result.Success();
        }

        await RevokeFamilyAsync(
            storedToken.FamilyId,
            _timeProvider.GetUtcNow(),
            NormalizeIp(remoteIpAddress),
            "User signed out.",
            cancellationToken);

        await _identityDbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<AccessToken> IssueAccessTokenAsync(AppUser user)
    {
        var userClaims = await _userManager.GetClaimsAsync(user);
        var roles = await _userManager.GetRolesAsync(user);
        var permissions = new HashSet<string>(StringComparer.Ordinal);

        foreach (var roleName in roles)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role is null)
            {
                continue;
            }

            var roleClaims = await _roleManager.GetClaimsAsync(role);
            foreach (var claim in roleClaims)
            {
                if (claim.Type == IdentityConstants.PermissionClaimType && !string.IsNullOrWhiteSpace(claim.Value))
                {
                    permissions.Add(claim.Value);
                }
            }
        }

        return _jwtFactory.GenerateEncodedToken(
            user.Id,
            user.Email ?? user.UserName ?? string.Empty,
            userClaims.ToArray(),
            roles.ToArray(),
            permissions.ToArray());
    }

    private async Task RevokeFamilyAsync(
        Guid familyId,
        DateTimeOffset now,
        string? revokedByIp,
        string reason,
        CancellationToken cancellationToken)
    {
        var activeFamilyTokens = await _identityDbContext.RefreshTokens
            .Where(rt => rt.FamilyId == familyId && rt.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeFamilyTokens)
        {
            token.Revoke(now, revokedByIp, reason);
        }
    }

    private async Task PruneExpiredTokensAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Keep recently revoked tokens for reuse detection; prune only tokens well past expiration.
        var cutoff = now.AddDays(-7);
        var expired = await _identityDbContext.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.ExpiresAtUtc < cutoff)
            .ToListAsync(cancellationToken);

        if (expired.Count > 0)
        {
            _identityDbContext.RefreshTokens.RemoveRange(expired);
        }
    }

    private static Error MapIdentityError(IEnumerable<IdentityError> errors, string fallbackCode)
    {
        var first = errors.FirstOrDefault();
        if (first is null)
        {
            return Error.Validation(fallbackCode, "Identity operation failed.");
        }

        var code = first.Code;
        return code is "DuplicateEmail" or "DuplicateUserName"
            ? Error.Conflict(code, first.Description)
            : Error.Validation(code, first.Description);
    }

    private static string? NormalizeIp(string? remoteIpAddress)
    {
        if (string.IsNullOrWhiteSpace(remoteIpAddress))
        {
            return null;
        }

        return remoteIpAddress.Length <= 45 ? remoteIpAddress : remoteIpAddress[..45];
    }
}
