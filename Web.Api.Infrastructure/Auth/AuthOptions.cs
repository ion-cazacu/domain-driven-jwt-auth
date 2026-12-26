using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Security settings controlling JWT signing, validation, and refresh token transport.
/// </summary>
public sealed class AuthOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "AuthOptions";

    /// <summary>Minimum required UTF-8 byte length for HS256 signing secrets.</summary>
    public const int MinimumSecretKeyBytes = 32;

    /// <summary>
    /// Symmetric HS256 signing secret. Must be provided via environment variables or user secrets
    /// and contain at least 32 UTF-8 bytes (256 bits).
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Lifetime of issued refresh tokens in days.</summary>
    [Range(1, 90)]
    public int RefreshTokenDays { get; set; } = 7;

    /// <summary>Allowed clock skew in seconds during JWT lifetime validation.</summary>
    [Range(0, 60)]
    public int ClockSkewSeconds { get; set; }

    /// <summary>
    /// When <see langword="true"/>, JWT bearer middleware requires HTTPS metadata.
    /// Defaults to <see langword="true"/> for secure production behavior.
    /// </summary>
    public bool RequireHttpsMetadata { get; set; } = true;

    /// <summary>Name of the HttpOnly cookie carrying the refresh token.</summary>
    [Required(AllowEmptyStrings = false)]
    public string RefreshTokenCookieName { get; set; } = "refreshToken";

    /// <summary>Cookie path restricting refresh token transmission to auth endpoints.</summary>
    [Required(AllowEmptyStrings = false)]
    public string RefreshTokenCookiePath { get; set; } = "/api/auth";

    /// <summary>SameSite policy applied to the refresh token cookie.</summary>
    public SameSiteMode CookieSameSite { get; set; } = SameSiteMode.Strict;

    /// <summary>
    /// When <see langword="false"/> (default), refresh tokens are transported strictly via
    /// HttpOnly, Secure cookies. Set to <see langword="true"/> to also accept and return
    /// refresh tokens in the JSON body for non-browser CLI or mobile clients.
    /// </summary>
    public bool EnableRefreshTokenInBody { get; set; }
}

/// <summary>
/// Validates <see cref="AuthOptions"/> on startup to guarantee strong cryptographic defaults.
/// </summary>
internal sealed class AuthOptionsValidator : IValidateOptions<AuthOptions>
{
    public ValidateOptionsResult Validate(string? name, AuthOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SecretKey))
        {
            return ValidateOptionsResult.Fail(
                $"{AuthOptions.SectionName}:{nameof(AuthOptions.SecretKey)} must be configured via user secrets or environment variables.");
        }

        var keyBytes = Encoding.UTF8.GetByteCount(options.SecretKey);
        if (keyBytes < AuthOptions.MinimumSecretKeyBytes)
        {
            return ValidateOptionsResult.Fail(
                $"{AuthOptions.SectionName}:{nameof(AuthOptions.SecretKey)} must be at least {AuthOptions.MinimumSecretKeyBytes} UTF-8 bytes (256 bits) for HS256.");
        }

        return ValidateOptionsResult.Success;
    }
}
