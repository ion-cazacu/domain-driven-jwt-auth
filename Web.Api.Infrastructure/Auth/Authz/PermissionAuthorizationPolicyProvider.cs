using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Web.Api.Infrastructure.Auth.Authz;

public class PermissionAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options) : base(options)
    {
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        var policy = await base.GetPolicyAsync(policyName);
        if (policy != null)
        {
            return policy;
        }

        var requirement = new PermissionRequirement(policyName);

        return new AuthorizationPolicyBuilder()
            .AddRequirements(requirement)
            .Build();
    }
}
