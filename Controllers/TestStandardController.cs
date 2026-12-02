using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.TestStandardDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestStandardController : BaseController
    {
        private readonly ITestStandardService _service;

        public TestStandardController(ITestStandardService service)
        {
            _service = service;
        }

        // POST /api/TestStandard
        [HttpPost]
        [RequirePermission("TEST_STANDARD", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateTestStandardDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStandard,
                AuditAction.Create,
                $"Created {dto.TestStandardName} in Test Standard Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/TestStandard/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestStandard
        [HttpGet]
        [RequirePermission("TEST_STANDARD", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestStandard/{id}
        [HttpGet("{id}")]
        [RequirePermission("TEST_STANDARD", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test standard not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/TestStandard/{id}
        [HttpPut("{id}")]
        [RequirePermission("TEST_STANDARD", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestStandardDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStandard,
                AuditAction.Update,
                $"Updated {dto.TestStandardName} in Test Standard Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test standard not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/TestStandard/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("TEST_STANDARD", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStandard,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.TestStandardName} in Test Standard Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test standard not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/TestStandard/{id}
        [HttpDelete("{id}")]
        [RequirePermission("TEST_STANDARD", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestStandard,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveTestStandardAsync(id)} in Test Standard Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test standard not found."
                });

            return Ok(new { Message = "Test standard deleted successfully." });
        }
    }
}