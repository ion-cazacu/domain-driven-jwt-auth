namespace Web.Api.Infrastructure.Interfaces;

/// <summary>
/// Generates cryptographically strong opaque refresh tokens and computes constant-time hashes.
/// </summary>
public interface ITokenFactory
{
    /// <summary>Generates a Base64Url-encoded cryptographically random token.</summary>
    string GenerateToken(int byteLength = 32);

    /// <summary>Computes a deterministic SHA-256 hash of a raw token for secure storage and lookup.</summary>
    string HashToken(string rawToken);
}
