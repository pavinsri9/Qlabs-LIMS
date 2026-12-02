using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.PermissionTypeDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionTypeController : BaseController
    {
        private readonly IPermissionTypeService _permissionTypeService;

        public PermissionTypeController(IPermissionTypeService permissionTypeService)
        {
            _permissionTypeService = permissionTypeService;
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _permissionTypeService.GetDropdownAsync();
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet]
        [RequirePermission("PERMISSION_TYPE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _permissionTypeService.GetAllAsync();
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [RequirePermission("PERMISSION_TYPE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _permissionTypeService.GetByIdAsync(id);
            if (result.IsFailed)
            {
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Permission type not found" });
            }
            return Ok(result.Value);
        }

        [HttpPost]
        [RequirePermission("PERMISSION_TYPE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreatePermissionTypeDto dto)
        {
            if (CurrentUserBioId <= 0)
                return BadRequest(new { Message = "Invalid UserBio_ID" });

            var result = await ExecuteWithAuditAsync(
                AuditScreens.PermissionTypes,
                AuditAction.Create,
                $"Created {dto.Name} ({dto.Code}) in Permission Types",
                () => _permissionTypeService.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Permission type successfully created", Data = result.Value });
        }

        [HttpPut("{id}")]
        [RequirePermission("PERMISSION_TYPE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePermissionTypeDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PermissionTypes,
                AuditAction.Update,
                $"Updated {dto.Name} ({dto.Code}) in Permission Types",
                () => _permissionTypeService.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Permission type successfully updated", Data = result.Value });
        }

        // PATCH /api/PermissionType/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("PERMISSION_TYPE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PermissionTypes,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.Name} in Permission Types",
                () => _permissionTypeService.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
            {
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Permission type not found." });
            }

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        [HttpDelete("{id}")]
        [RequirePermission("PERMISSION_TYPE", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PermissionTypes,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolvePermissionTypeAsync(id)} in Permission Types",
                () => _permissionTypeService.DeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Permission type deleted successfully" });
        }
    }
}
