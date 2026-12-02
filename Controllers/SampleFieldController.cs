using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.Common;
using Qlabs.Models.DTOs.SampleFieldDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SampleFieldController : BaseController
    {
        private readonly ISampleFieldService _service;

        public SampleFieldController(ISampleFieldService service)
        {
            _service = service;
        }

        // GET /api/SampleField
        [HttpGet]
        [RequirePermission("FIELD_MASTER", "VIEW")]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
        {
            var result = await _service.GetAllAsync(includeInactive);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/SampleField/{id}
        [HttpGet("{id}")]
        [RequirePermission("FIELD_MASTER", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Sample field not found." });

            return Ok(result.Value);
        }

        // GET /api/SampleField/by-category/{categoryId}
        [HttpGet("by-category/{categoryId}")]
        [RequirePermission("SAMPLE_DETAILS", "VIEW")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var result = await _service.GetFieldsByCategoryIdAsync(categoryId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // POST /api/SampleField
        [HttpPost]
        [RequirePermission("FIELD_MASTER", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateSampleFieldDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleField,
                AuditAction.Create,
                $"Created {dto.FieldName} in Sample Field Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Sample field created successfully", Data = result.Value });
        }

        // PUT /api/SampleField/{id}
        [HttpPut("{id}")]
        [RequirePermission("FIELD_MASTER", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSampleFieldDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleField,
                AuditAction.Update,
                $"Updated {dto.FieldName} in Sample Field Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Sample field updated successfully" });
        }

        // DELETE /api/SampleField/{id}
        [HttpDelete("{id}")]
        [RequirePermission("FIELD_MASTER", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleField,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveSampleFieldAsync(id)} in Sample Field Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Sample field not found." });

            return Ok(new { Message = "Sample field deleted successfully." });
        }

        // PATCH /api/SampleField/{id}/status
        [HttpPatch("{id}/status")]
        [RequirePermission("FIELD_MASTER", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleField,
                AuditAction.Update,
                async () =>
                {
                    var (name, active) = await AuditTarget.ResolveSampleFieldStatusAsync(id);
                    return $"{(active ? "Activated" : "Deactivated")} {name} in Sample Field Master";
                },
                () => _service.ToggleStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Sample field not found." });

            return Ok(new { Message = "Status updated successfully" });
        }
    }
}

