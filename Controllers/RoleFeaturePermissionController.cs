using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.RoleFeaturePermissionDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RoleFeaturePermissionController : BaseController
    {
        private readonly IRoleFeaturePermissionService _roleFeaturePermissionService;

        public RoleFeaturePermissionController(IRoleFeaturePermissionService roleFeaturePermissionService)
        {
            _roleFeaturePermissionService = roleFeaturePermissionService;
        }

        /// <summary>
        /// Retrieves the full role permission matrix with feature and permission details.
        /// </summary>
        [HttpGet("role/{roleId}")]
        [RequirePermission("ROLE_PRIVILEGE", "VIEW")]
        public async Task<IActionResult> GetRolePermissionMatrix(int roleId)
        {
            var result = await _roleFeaturePermissionService.GetRolePermissionMatrixAsync(roleId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        /// <summary>
        /// Bulk assigns permissions for a role in a single atomic transaction.
        /// </summary>
        [HttpPost("role/{roleId}")]
        [RequirePermission("ROLE_PRIVILEGE", "CREATE")]
        public async Task<IActionResult> BulkAssignPermissions(
            int roleId,
            [FromBody] List<BulkAssignRolePermissionsDto> permissions)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.RolePrivileges,
                AuditAction.Update,
                async () => $"Updated Role Privileges for {await AuditTarget.ResolveRoleAsync(roleId)} ({permissions?.Count ?? 0} features)",
                () => _roleFeaturePermissionService.BulkAssignPermissionsAsync(
                    roleId,
                    permissions,
                    CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Permissions saved successfully" });
        }
    }
}
