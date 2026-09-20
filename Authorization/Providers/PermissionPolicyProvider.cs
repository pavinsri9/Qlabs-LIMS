using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Qlabs.Authorization.Attributes;
using Qlabs.Authorization.Requirements;

namespace Qlabs.Authorization.Providers
{
    public class PermissionPolicyProvider : IAuthorizationPolicyProvider
    {
        private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;

        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }

        public async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(RequirePermissionAttribute.PolicyPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var payload = policyName.Substring(RequirePermissionAttribute.PolicyPrefix.Length);
                var colonIndex = payload.IndexOf(':');

                if (colonIndex > 0 && colonIndex < payload.Length - 1)
                {
                    var featureCode = payload.Substring(0, colonIndex).Trim().ToUpperInvariant();
                    var permissionCode = payload.Substring(colonIndex + 1).Trim().ToUpperInvariant();

                    var policy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .AddRequirements(new PermissionRequirement(featureCode, permissionCode))
                        .Build();

                    return policy;
                }
            }

            return await _fallbackPolicyProvider.GetPolicyAsync(policyName);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _fallbackPolicyProvider.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallbackPolicyProvider.GetFallbackPolicyAsync();
    }
}
