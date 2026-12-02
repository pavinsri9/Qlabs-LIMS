using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.LabLocationDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LabLocationController : BaseController
    {
        private readonly ILabLocationService _service;

        public LabLocationController(ILabLocationService service)
        {
            _service = service;
        }

        // POST /api/LabLocation
        [HttpPost]
        [RequirePermission("LAB_LOCATION", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateLabLocationDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.LabLocation,
                AuditAction.Create,
                $"Created {dto.LabName} in Lab Location Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/LabLocation/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/LabLocation
        [HttpGet]
        [RequirePermission("LAB_LOCATION", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/LabLocation/{id}
        [HttpGet("{id}")]
        [RequirePermission("LAB_LOCATION", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Lab location not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/LabLocation/{id}
        [HttpPut("{id}")]
        [RequirePermission("LAB_LOCATION", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLabLocationDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.LabLocation,
                AuditAction.Update,
                $"Updated {dto.LabName} in Lab Location Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Lab location not found."
                });

            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // PATCH /api/LabLocation/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("LAB_LOCATION", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.LabLocation,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.LabName} in Lab Location Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Lab location not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/LabLocation/{id}
        [HttpDelete("{id}")]
        [RequirePermission("LAB_LOCATION", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.LabLocation,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveLabLocationAsync(id)} in Lab Location Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Lab location not found."
                });

            return Ok(new { Message = "Lab location deleted successfully." });
        }
    }
}
