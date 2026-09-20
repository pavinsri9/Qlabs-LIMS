using System;
using Microsoft.AspNetCore.Authorization;

namespace Qlabs.Authorization.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class RequirePermissionAttribute : AuthorizeAttribute
    {
        public const string PolicyPrefix = "Permission:";

        public string FeatureCode { get; }
        public string PermissionCode { get; }

        public RequirePermissionAttribute(string featureCode, string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(featureCode))
                throw new ArgumentException("Feature code cannot be null or empty.", nameof(featureCode));

            if (string.IsNullOrWhiteSpace(permissionCode))
                throw new ArgumentException("Permission code cannot be null or empty.", nameof(permissionCode));

            FeatureCode = featureCode.Trim().ToUpperInvariant();
            PermissionCode = permissionCode.Trim().ToUpperInvariant();

            Policy = $"{PolicyPrefix}{FeatureCode}:{PermissionCode}";
        }
    }
}
