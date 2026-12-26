namespace Web.Api.Core.Dtos.Identity;

/// <summary>
/// Lightweight, claims-free summary of an identity user exposed to <c>Web.Api.Core</c>.
/// </summary>
/// <param name="Id">Identity user identifier.</param>
/// <param name="Email">User email address.</param>
/// <param name="UserName">Identity username.</param>
public sealed record IdentityUserSummary(Guid Id, string Email, string UserName);
