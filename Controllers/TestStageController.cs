using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.TestStageDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestStageController : BaseController
    {
        private readonly ITestStageService _service;

        public TestStageController(ITestStageService service)
        {
            _service = service;
        }

        // POST /api/TestStage
        [HttpPost]
        [RequirePermission("TEST_STAGE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateTestStageDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStage,
                AuditAction.Create,
                $"Created {dto.Name} in Test Stage Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/TestStage/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestStage
        [HttpGet]
        [RequirePermission("TEST_STAGE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestStage/{id}
        [HttpGet("{id}")]
        [RequirePermission("TEST_STAGE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test stage not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/TestStage/{id}
        [HttpPut("{id}")]
        [RequirePermission("TEST_STAGE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestStageDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStage,
                AuditAction.Update,
                $"Updated {dto.Name} in Test Stage Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test stage not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/TestStage/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("TEST_STAGE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStage,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.Name} in Test Stage Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test stage not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/TestStage/{id}
        [HttpDelete("{id}")]
        [RequirePermission("TEST_STAGE", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStage,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveTestStageAsync(id)} in Test Stage Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test stage not found."
                });

            return Ok(new { Message = "Test stage deleted successfully." });
        }
    }
}
