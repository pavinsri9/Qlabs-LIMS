using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.ColorClassificationDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ColorClassificationController : BaseController
    {
        private readonly IColorClassificationService _service;

        public ColorClassificationController(IColorClassificationService service)
        {
            _service = service;
        }

        // POST /api/ColorClassification
        [HttpPost]
        [RequirePermission("COLOR_CLASSIFICATION", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateColorClassificationDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.ColorClassification,
                AuditAction.Create,
                $"Created {dto.ClassificationName} in Color Classification Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/ColorClassification/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/ColorClassification
        [HttpGet]
        [RequirePermission("COLOR_CLASSIFICATION", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/ColorClassification/{id}
        [HttpGet("{id}")]
        [RequirePermission("COLOR_CLASSIFICATION", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color classification not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/ColorClassification/{id}
        [HttpPut("{id}")]
        [RequirePermission("COLOR_CLASSIFICATION", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateColorClassificationDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.ColorClassification,
                AuditAction.Update,
                $"Updated {dto.ClassificationName} in Color Classification Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
            {
                var msg = result.Errors.FirstOrDefault()?.Message ?? "Color classification not found.";
                if (msg.Contains("not found", System.StringComparison.OrdinalIgnoreCase))
                    return NotFound(new { Message = msg });

                return BadRequest(new { Message = msg });
            }

            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // PATCH /api/ColorClassification/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("COLOR_CLASSIFICATION", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.ColorClassification,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.ClassificationName} in Color Classification Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color classification not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/ColorClassification/{id}
        [HttpDelete("{id}")]
        [RequirePermission("COLOR_CLASSIFICATION", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.ColorClassification,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveColorClassificationAsync(id)} in Color Classification Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
            {
                var msg = result.Errors.FirstOrDefault()?.Message ?? "Color classification not found.";
                if (msg.Contains("not found", System.StringComparison.OrdinalIgnoreCase))
                    return NotFound(new { Message = msg });

                return BadRequest(new { Message = msg });
            }

            return Ok(new { Message = "Color classification deleted successfully." });
        }
    }
}
