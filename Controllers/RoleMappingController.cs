using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Qlabs.Authorization.Attributes;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RoleMappingController : BaseController
    {
        private readonly IRoleMappingService _roleMappingService;

        public RoleMappingController(IRoleMappingService roleMappingService)
        {
            _roleMappingService = roleMappingService;
        }
        [HttpGet("{userId}/{roleId}")]
        [RequirePermission("ROLE_MAPPING", "VIEW")]
        public async Task<IActionResult> GetByUserAndRoleId(int userId, int roleId)
        {
            var result = await _roleMappingService.GetByUserAndRoleIdAsync(userId, roleId);
            if (result.IsFailed)
            {
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Role mapping not found" });
            }
            return Ok(result.Value);
        }

        [HttpGet]
        [RequirePermission("ROLE_MAPPING", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _roleMappingService.GetAllAsync();
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("user/{userId}")]
        [RequirePermission("ROLE_MAPPING", "VIEW")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _roleMappingService.GetUserRoleMappingsAsync(userId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpPost]
        [RequirePermission("ROLE_MAPPING", "CREATE")]
        public async Task<IActionResult> AssignRole([FromBody] RoleMappingRequest request)
        {
            var result = await _roleMappingService.AssignRoleAsync(request.UserId, request.RoleId, CurrentUserBioId);
            if (result.IsFailed)
            {
                return BadRequest(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to assign role." });
            }

            return Ok(new
            {
                Message = "Role assigned successfully",
                Data = result.Value
            });
        }

        [HttpDelete("{id}")]
        [RequirePermission("ROLE_MAPPING", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _roleMappingService.DeleteAsync(id, CurrentUserBioId);
            if (result.IsFailed)
            {
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Role mapping not found or could not be deleted." });
            }

            return Ok(new { Message = "Role mapping deleted successfully" });
        }
    }

    public class RoleMappingRequest
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
