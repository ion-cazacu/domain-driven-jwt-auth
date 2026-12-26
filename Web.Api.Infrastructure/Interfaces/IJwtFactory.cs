using System.Security.Claims;
using Web.Api.Core.Dtos.Identity;

namespace Web.Api.Infrastructure.Interfaces;

/// <summary>
/// Generates signed JWT access tokens from authenticated user claims.
/// </summary>
public interface IJwtFactory
{
    /// <summary>Creates a signed compact JWT access token for the specified identity claims.</summary>
    AccessToken GenerateEncodedToken(
        Guid userId,
        string email,
        IReadOnlyCollection<Claim> userClaims,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permissions);
}
