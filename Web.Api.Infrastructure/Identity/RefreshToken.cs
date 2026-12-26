namespace Web.Api.Infrastructure.Identity;

/// <summary>
/// Persistence entity representing a hashed refresh token belonging to a rotation family.
/// </summary>
public sealed class RefreshToken
{
    /// <summary>Primary key identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Owning identity user identifier.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Shared identifier grouping rotated tokens so replay revokes the entire chain.</summary>
    public Guid FamilyId { get; private set; }

    /// <summary>SHA-256 hash of the opaque refresh token (plaintext tokens are never persisted).</summary>
    public string TokenHash { get; private set; } = string.Empty;

    /// <summary>UTC timestamp when the token was issued.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }

    /// <summary>UTC timestamp when the token expires.</summary>
    public DateTimeOffset ExpiresAtUtc { get; private set; }

    /// <summary>Caller IP address recorded when the token was issued.</summary>
    public string? CreatedByIp { get; private set; }

    /// <summary>UTC timestamp when the token was revoked, if revoked.</summary>
    public DateTimeOffset? RevokedAtUtc { get; private set; }

    /// <summary>Caller IP address recorded when the token was revoked.</summary>
    public string? RevokedByIp { get; private set; }

    /// <summary>SHA-256 hash of the replacement token issued during rotation.</summary>
    public string? ReplacedByTokenHash { get; private set; }

    /// <summary>Audit reason explaining why the token was revoked.</summary>
    public string? ReasonRevoked { get; private set; }

    /// <summary>Navigation back to the owning identity user.</summary>
    public AppUser User { get; private set; } = null!;

    // Required by EF Core materialization
    private RefreshToken()
    {
    }

    /// <summary>Creates a new active refresh token record.</summary>
    public RefreshToken(
        Guid userId,
        Guid familyId,
        string tokenHash,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc,
        string? createdByIp)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        Id = Guid.CreateVersion7();
        UserId = userId;
        FamilyId = familyId;
        TokenHash = tokenHash;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
        CreatedByIp = createdByIp;
    }

    /// <summary>Gets a value indicating whether the token has been revoked.</summary>
    public bool IsRevoked => RevokedAtUtc.HasValue;

    /// <summary>Determines whether the token is expired as of <paramref name="now"/>.</summary>
    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAtUtc;

    /// <summary>Determines whether the token is currently active (not revoked and not expired).</summary>
    public bool IsActive(DateTimeOffset now) => !IsRevoked && !IsExpired(now);

    /// <summary>Marks the token as revoked with optional replacement hash and audit metadata.</summary>
    public void Revoke(
        DateTimeOffset revokedAtUtc,
        string? revokedByIp,
        string reason,
        string? replacedByTokenHash = null)
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAtUtc = revokedAtUtc;
        RevokedByIp = revokedByIp;
        ReasonRevoked = reason;
        ReplacedByTokenHash = replacedByTokenHash;
    }
}
