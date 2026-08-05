using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _roleMappingService.GetUserRoleMappingsAsync(userId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            var response = result.Value.Select(rm => new RoleMappingFliter
            {
                Id     = rm.Id,
                UserId = rm.UserId,
                RoleId = rm.RoleId
            });

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole([FromBody] RoleMappingRequest request)
        {
            var result = await _roleMappingService.AssignRoleAsync(request.UserId, request.RoleId);
            if (result.IsFailed)
            {
                return BadRequest(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to assign role." });
            }

            return Ok(new
            {
                Message = "Role assigned successfully"
            });
        }
    }

    public class RoleMappingRequest
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
