using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.TestMethodDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestMethodController : BaseController
    {
        private readonly ITestMethodService _service;

        public TestMethodController(ITestMethodService service)
        {
            _service = service;
        }

        // POST /api/TestMethod
        [HttpPost]
        [RequirePermission("TEST_METHOD", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateTestMethodDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMethod,
                AuditAction.Create,
                $"Created Test Method '{dto.TestMethodName}' (Standard ID: {dto.TestStandardId})",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/TestMethod/dropdown?testStandardId=...
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] int? testStandardId = null)
        {
            var result = await _service.GetDropdownAsync(testStandardId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestMethod?testStandardId=...
        [HttpGet]
        [RequirePermission("TEST_METHOD", "VIEW")]
        public async Task<IActionResult> GetAll([FromQuery] int? testStandardId = null)
        {
            var result = await _service.GetAllAsync(testStandardId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestMethod/{id}
        [HttpGet("{id}")]
        [RequirePermission("TEST_METHOD", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/TestMethod/{id}
        [HttpPut("{id}")]
        [RequirePermission("TEST_METHOD", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestMethodDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMethod,
                AuditAction.Update,
                $"Updated Test Method ID {id} ('{dto.TestMethodName}', Standard ID: {dto.TestStandardId})",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });
            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // PATCH /api/TestMethod/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("TEST_METHOD", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMethod,
                AuditAction.Update,
                $"Toggled status for Test Method ID {id} to {(dto?.IsActive == true ? "Active" : "Inactive")}",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/TestMethod/{id}
        [HttpDelete("{id}")]
        [RequirePermission("TEST_METHOD", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestMethod,
                AuditAction.Delete,
                $"Deleted Test Method ID {id}",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });

            return Ok(new { Message = "Test method deleted successfully." });
        }
    }
}
