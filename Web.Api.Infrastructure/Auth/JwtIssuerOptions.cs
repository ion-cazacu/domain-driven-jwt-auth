using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace Web.Api.Infrastructure.Auth;

/// <summary>
/// Configuration governing JWT issuer, audience, lifetime, and signing credentials.
/// </summary>
public sealed class JwtIssuerOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "JwtIssuerOptions";

    /// <summary>Expected token issuer (<c>iss</c> claim).</summary>
    [Required(AllowEmptyStrings = false)]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Expected token audience (<c>aud</c> claim).</summary>
    [Required(AllowEmptyStrings = false)]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Access token lifetime in minutes.</summary>
    [Range(1, 1440)]
    public int ValidForMinutes { get; set; } = 15;

    /// <summary>Gets the access token lifetime as a <see cref="TimeSpan"/>.</summary>
    public TimeSpan ValidFor => TimeSpan.FromMinutes(ValidForMinutes);

    /// <summary>Gets or sets the cryptographic signing credentials configured at startup.</summary>
    public SigningCredentials? SigningCredentials { get; set; }
}
