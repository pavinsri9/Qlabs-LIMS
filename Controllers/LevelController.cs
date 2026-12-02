using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.LevelDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LevelController : BaseController
    {
        private readonly ILevelService _service;

        public LevelController(ILevelService service)
        {
            _service = service;
        }

        // POST /api/Level
        [HttpPost]
        [RequirePermission("LEVEL", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateLevelDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Level,
                AuditAction.Create,
                $"Created {dto.LevelName} in Level Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/Level/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Level
        [HttpGet]
        [RequirePermission("LEVEL", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Level/{id}
        [HttpGet("{id}")]
        [RequirePermission("LEVEL", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Level not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/Level/{id}
        [HttpPut("{id}")]
        [RequirePermission("LEVEL", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLevelDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Level,
                AuditAction.Update,
                $"Updated {dto.LevelName} in Level Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Level not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/Level/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("LEVEL", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Level,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.LevelName} in Level Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Level not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/Level/{id}
        [HttpDelete("{id}")]
        [RequirePermission("LEVEL", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Level,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveLevelAsync(id)} in Level Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Level not found."
                });

            return Ok(new { Message = "Level deleted successfully." });
        }
    }
}
