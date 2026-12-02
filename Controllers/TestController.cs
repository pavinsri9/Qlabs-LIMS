using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : BaseController
    {
        private readonly ITestService _service;

        public TestController(ITestService service)
        {
            _service = service;
        }

        // POST /api/Test
        [HttpPost]
        [RequirePermission("TEST", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateTestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMaster,
                AuditAction.Create,
                $"Created {dto.TestName} in Test Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/Test/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Test
        [HttpGet]
        [RequirePermission("TEST", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Test/{id}
        [HttpGet("{id}")]
        [RequirePermission("TEST", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/Test/{id}
        [HttpPut("{id}")]
        [RequirePermission("TEST", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMaster,
                AuditAction.Update,
                $"Updated {dto.TestName} in Test Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/Test/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("TEST", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMaster,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.TestName} in Test Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/Test/{id}
        [HttpDelete("{id}")]
        [RequirePermission("TEST", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMaster,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveTestAsync(id)} in Test Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });

            return Ok(new { Message = "Test deleted successfully." });
        }
    }
}
