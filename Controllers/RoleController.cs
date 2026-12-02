using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.API.Models.Entites;
using Qlabs.Authorization.Attributes;
using Qlabs.Controllers;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs;
using Qlabs.Models.Enums;
using Qlabs.Services.Implementation;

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

    [HttpGet("dropdown")]
    public async Task<IActionResult> GetDropdown()
    {
        var result = await _roleService.GetDropdownAsync();
        if (result.IsFailed)
        {
            return BadRequest(result.Errors.Select(e => e.Message));
        }

        return Ok(result.Value);
    }

    [HttpGet]
    [RequirePermission("ROLE", "VIEW")]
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
    [RequirePermission("ROLE", "VIEW")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _roleService.GetByIdAsync(id);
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
    [RequirePermission("ROLE", "CREATE")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDTOs dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.Role,
            AuditAction.Create,
            $"Created {dto.RoleName} Role in Role Master",
            () => _roleService.CreateRoleAsync(dto, CurrentUserBioId));

        if (result.IsFailed)
        {
            return BadRequest(result.Errors.Select(e => e.Message));
        }

        return Ok(new { Message = "Successfully saved" });
    }

    [HttpPut("{id}")]
    [RequirePermission("ROLE", "EDIT")]
    public async Task<IActionResult> Update(int id, [FromBody] RoleDto role)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.Role,
            AuditAction.Update,
            $"Updated {role.RoleName} Role in Role Master",
            () => _roleService.UpdateRoleAsync(id, role, CurrentUserBioId));

        if (result.IsFailed)
        {
            return NotFound(result.Errors.FirstOrDefault()?.Message ?? "Role not found.");
        }

        return Ok(new { Message = "Successfully updated" });
    }

    // PATCH /api/Role/{id}/status
    [HttpPatch("{id}/status")]
    [HttpPatch("{id}")]
    [RequirePermission("ROLE", "EDIT")]
    public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.Role,
            AuditAction.Update,
            updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.RoleName} Role in Role Master",
            () => _roleService.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

        if (result.IsFailed)
        {
            return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Role not found." });
        }

        return Ok(new { Message = "Status updated successfully", Data = result.Value });
    }
    
    [HttpDelete("{id}")]
    [RequirePermission("ROLE", "DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.Role,
            AuditAction.Delete,
            async () => $"Deleted {await AuditTarget.ResolveRoleAsync(id)} Role in Role Master",
            () => _roleService.DeleteRoleAsync(id, CurrentUserBioId));

        if (result.IsFailed)
        {
            return NotFound(result.Errors.FirstOrDefault()?.Message ?? "Role not found.");
        }

        return Ok(new { Message = "Role deleted successfully" });
    }
}
