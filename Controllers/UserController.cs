using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        
        [HttpPost]
        [RequirePermission("USER", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateUserDTO createUserDTO)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.UserManagement,
                AuditAction.Create,
                $"Created User '{createUserDTO.Username}' (BioId: {createUserDTO.UserBioId})",
                () => _userService.CreateUserAsync(createUserDTO, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new
            {
                Message = "Successfully saved",
            });
        }

        [HttpGet]
        [RequirePermission("USER", "VIEW")]
        public async Task<IActionResult> GetAll([FromQuery] UserFilterDTO filterDTO)
        {
            var result = await _userService.GetAllUsersAsync(filterDTO);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [RequirePermission("USER", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);

            if (result.IsFailed)
            {
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "User not found"
                });
            }

            return Ok(result.Value);
        }

        [HttpPut("{id}")]
        [RequirePermission("USER", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDTO userDTO)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.UserManagement,
                AuditAction.Update,
                $"Updated User ID {id} ('{userDTO.UserName}')",
                () => _userService.UpdateUserAsync(id, userDTO));

            if (result.IsFailed)
            {
                return NotFound(result.Errors.FirstOrDefault()?.Message ?? "User not found.");
            }

            return Ok(new { Message = "Successfully updated" });
        }

        [HttpDelete("{id}")]
        [RequirePermission("USER", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.UserManagement,
                AuditAction.Delete,
                $"Deleted User ID {id}",
                () => _userService.DeleteUserAsync(id, CurrentUserBioId));

            if (result.IsFailed)
            {
                return NotFound(result.Errors.FirstOrDefault()?.Message ?? "User not found.");
            }

            return Ok(new { Message = "User deleted successfully" });
        }
    }
}