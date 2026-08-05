using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MenuRoleMapController : BaseController
    {
        private readonly IMenuRoleMapService _menuRoleMapService;

        public MenuRoleMapController(IMenuRoleMapService menuRoleMapService)
        {
            _menuRoleMapService = menuRoleMapService;
        }

        // Full permission grid for a role - used to render the "manage privileges" screen.
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetByRole(int roleId)
        {
            var result = await _menuRoleMapService.GetByRoleIdAsync(roleId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        // Bulk save: replaces/creates the permission rows for the given role.
        [HttpPost("role/{roleId}")]
        public async Task<IActionResult> SavePermissions(int roleId, [FromBody] List<AssignMenuPermissionDto> permissions)
        {
            var result = await _menuRoleMapService.SavePermissionsAsync(roleId, permissions, CurrentUserBioId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Permissions saved successfully" });
        }

        
    }
}
