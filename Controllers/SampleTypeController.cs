using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.SampleTypeDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SampleTypeController : BaseController
    {
        private readonly ISampleTypeService _service;

        public SampleTypeController(ISampleTypeService service)
        {
            _service = service;
        }

        // POST /api/SampleType
        [HttpPost]
        [RequirePermission("SAMPLE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateSampleTypeDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleType,
                AuditAction.Create,
                $"Created {dto.SampleName} in Sample Type Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/SampleType/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/SampleType
        [HttpGet]
        [RequirePermission("SAMPLE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/SampleType/{id}
        [HttpGet("{id}")]
        [RequirePermission("SAMPLE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Sample type not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/SampleType/{id}
        [HttpPut("{id}")]
        [RequirePermission("SAMPLE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSampleTypeDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleType,
                AuditAction.Update,
                $"Updated {dto.SampleName} in Sample Type Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Sample type not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/SampleType/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("SAMPLE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleType,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.SampleName} in Sample Type Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Sample type not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/SampleType/{id}
        [HttpDelete("{id}")]
        [RequirePermission("SAMPLE", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.SampleType,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveSampleTypeAsync(id)} in Sample Type Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Sample type not found."
                });

            return Ok(new { Message = "Sample type deleted successfully." });
        }
    }
}
