using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Web.Api.Core.Constants;

namespace Web.Api.Infrastructure.Auth.Authz;

/// <summary>
/// Dynamically builds authorization policies only for policy names prefixed with
/// <see cref="IdentityConstants.PermissionPrefix"/>, always requiring an authenticated user.
/// </summary>
public sealed class PermissionAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    /// <summary>Initializes a new instance of <see cref="PermissionAuthorizationPolicyProvider"/>.</summary>
    public PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        var policy = await base.GetPolicyAsync(policyName);
        if (policy is not null)
        {
            return policy;
        }

        if (!policyName.StartsWith(IdentityConstants.PermissionPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(policyName))
            .Build();
    }
}
