using Microsoft.AspNetCore.Authorization;

namespace Qlabs.Authorization.Requirements
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string FeatureCode { get; }
        public string PermissionCode { get; }

        public PermissionRequirement(string featureCode, string permissionCode)
        {
            FeatureCode = featureCode;
            PermissionCode = permissionCode;
        }
    }
}
