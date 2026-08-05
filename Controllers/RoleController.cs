using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.API.Models.Entites;
using Qlabs.Models.DTOs;
using Qlabs.Services.Implementation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Qlabs.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoleController : BaseController
{
    private readonly IRoleService _roleService;

    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] RoleFilterDto filterDto)
    {
        var result = await _roleService.RoleFilterAsync(filterDto);
        if (result.IsFailed)
        {
            return BadRequest(result.Errors.Select(e => e.Message));
        }

        return Ok(result.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int roleId)
    {
        var result = await _roleService.GetByIdAsync(roleId);
        if (result.IsFailed)
        {
            return NotFound(new
            {
                Message = result.Errors.FirstOrDefault()?.Message ?? "Role not found"
            });
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDTOs dto)
    {
        var result = await _roleService.CreateRoleAsync(dto, CurrentUserBioId);
        if (result.IsFailed)
        {
            return BadRequest(result.Errors.Select(e => e.Message));
        }

        return Ok("Role Created Successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int roleId, [FromBody] RoleDto role)
    {
        var result = await _roleService.UpdateRoleAsync(roleId, role, CurrentUserBioId);
        if (result.IsFailed)
        {
            return NotFound(result.Errors.FirstOrDefault()?.Message ?? "Role not found.");
        }

        return Ok(result.Value);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int roleId)
    {
        var result = await _roleService.DeleteRoleAsync(roleId, CurrentUserBioId);
        if (result.IsFailed)
        {
            return NotFound(result.Errors.FirstOrDefault()?.Message ?? "Role not found.");
        }

        return Ok("Role deleted successfully");
    }
}