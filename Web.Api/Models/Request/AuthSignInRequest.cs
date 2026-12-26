using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models.Request;

/// <summary>
/// Request payload for authenticating with email and password credentials.
/// </summary>
public sealed class AuthSignInRequest
{
    /// <summary>User email address.</summary>
    [Required, EmailAddress]
    public required string Email { get; init; }

    /// <summary>Account password.</summary>
    [Required]
    public required string Password { get; init; }
}
