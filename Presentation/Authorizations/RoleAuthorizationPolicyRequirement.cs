using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Presentation.Authorizations;

public class RoleAuthorizationPolicyRequirement : DefaultAuthorizationPolicyProvider
{
    public RoleAuthorizationPolicyRequirement(IOptions<AuthorizationOptions> options) : base(options)
    {
    }
    public override async Task<AuthorizationPolicy> GetPolicyAsync(string policyName)
    {
        AuthorizationPolicy policy= await base.GetPolicyAsync(policyName);
        if (policy is not null)
        {
            return policy;
        }
        return new AuthorizationPolicyBuilder()
            .AddRequirements(new RoleRequirement(policyName))
            .Build();
    }
}