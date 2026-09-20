using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Qlabs.Authorization.Requirements;
using Qlabs.Authorization.Services;

namespace Qlabs.Authorization.Handlers
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionChecker _permissionChecker;
        private readonly ILogger<PermissionAuthorizationHandler> _logger;

        public PermissionAuthorizationHandler(
            IPermissionChecker permissionChecker,
            ILogger<PermissionAuthorizationHandler> logger)
        {
            _permissionChecker = permissionChecker;
            _logger = logger;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            // 1. Check authenticated user
            if (context.User?.Identity == null || !context.User.Identity.IsAuthenticated)
            {
                _logger.LogDebug("PermissionAuthorizationHandler: User is not authenticated.");
                return;
            }

            // 2. Read RoleId from JWT claim
            var roleClaim = context.User.FindFirst("RoleId")?.Value;

            // 3. Validate RoleId
            if (string.IsNullOrWhiteSpace(roleClaim) || !long.TryParse(roleClaim, out var roleId) || roleId <= 0)
            {
                _logger.LogWarning("PermissionAuthorizationHandler: RoleId claim is missing or invalid on authenticated user.");
                return;
            }

            // 4. Check permission via PermissionChecker
            var hasPermission = await _permissionChecker.HasPermissionAsync(
                roleId,
                requirement.FeatureCode,
                requirement.PermissionCode);

            // 5. If permission exists: context.Succeed(requirement)
            if (hasPermission)
            {
                context.Succeed(requirement);
            }
            else
            {
                _logger.LogInformation(
                    "PermissionAuthorizationHandler: Role {RoleId} denied permission {PermissionCode} on feature {FeatureCode}.",
                    roleId,
                    requirement.PermissionCode,
                    requirement.FeatureCode);
            }
            // 6. If permission does not exist: do not call Succeed()
        }
    }
}
