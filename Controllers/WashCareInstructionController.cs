using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.WashCareInstructionDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WashCareInstructionController : BaseController
    {
        private readonly IWashCareInstructionService _service;

        public WashCareInstructionController(IWashCareInstructionService service)
        {
            _service = service;
        }

        // POST /api/WashCareInstruction
        [HttpPost]
        [RequirePermission("WASH_CARE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateWashCareInstructionDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.WashCare,
                AuditAction.Create,
                $"Created {dto.WashCareInstructionName} in Wash Care Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/WashCareInstruction/dropdown?groupId=...
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] int? groupId = null)
        {
            var result = await _service.GetDropdownAsync(groupId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/WashCareInstruction
        [HttpGet]
        [RequirePermission("WASH_CARE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/WashCareInstruction/{id}
        [HttpGet("{id}")]
        [RequirePermission("WASH_CARE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Wash care instruction not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/WashCareInstruction/{id}
        [HttpPut("{id}")]
        [RequirePermission("WASH_CARE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWashCareInstructionDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.WashCare,
                AuditAction.Update,
                $"Updated {dto.WashCareInstructionName} in Wash Care Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Wash care instruction not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/WashCareInstruction/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("WASH_CARE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.WashCare,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.WashCareInstructionName} in Wash Care Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Wash care instruction not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/WashCareInstruction/{id}
        [HttpDelete("{id}")]
        [RequirePermission("WASH_CARE", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.WashCare,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveWashCareAsync(id)} in Wash Care Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Wash care instruction not found."
                });

            return Ok(new { Message = "Wash care instruction soft-deleted successfully." });
        }
    }
}
