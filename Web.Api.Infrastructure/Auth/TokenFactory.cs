using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Web.Api.Infrastructure.Interfaces;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Generates URL-safe cryptographically random refresh tokens and SHA-256 hashes.
/// </summary>
public sealed class TokenFactory : ITokenFactory
{
    /// <inheritdoc />
    public string GenerateToken(int byteLength = 32)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(byteLength, 32);
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return WebEncoders.Base64UrlEncode(bytes);
    }

    /// <inheritdoc />
    public string HashToken(string rawToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rawToken);
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexStringLower(hashBytes);
    }
}
