using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Qlabs.Authorization.Attributes;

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
            var result = await _userService.CreateUserAsync(createUserDTO, CurrentUserBioId);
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
            var result = await _userService.UpdateUserAsync(id, userDTO);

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
            var result = await _userService.DeleteUserAsync(id, CurrentUserBioId);

            if (result.IsFailed)
            {
                return NotFound(result.Errors.FirstOrDefault()?.Message ?? "User not found.");
            }

            return Ok(new { Message = "User deleted successfully" });
        }
    }
}