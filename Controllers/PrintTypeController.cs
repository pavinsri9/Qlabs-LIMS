using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.PrintTypeDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PrintTypeController : BaseController
    {
        private readonly IPrintTypeService _service;

        public PrintTypeController(IPrintTypeService service)
        {
            _service = service;
        }

        // POST /api/PrintType
        [HttpPost]
        [RequirePermission("PRINT_TYPE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreatePrintTypeDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PrintType,
                AuditAction.Create,
                $"Created {dto.PrintTyp} in Print Type Master",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/PrintType/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/PrintType
        [HttpGet]
        [RequirePermission("PRINT_TYPE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/PrintType/{id}
        [HttpGet("{id}")]
        [RequirePermission("PRINT_TYPE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Print type not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/PrintType/{id}
        [HttpPut("{id}")]
        [RequirePermission("PRINT_TYPE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePrintTypeDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PrintType,
                AuditAction.Update,
                $"Updated {dto.PrintTyp} in Print Type Master",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Print type not found."
                });
            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/PrintType/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("PRINT_TYPE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PrintType,
                AuditAction.Update,
                updated => $"{(updated.IsActive ? "Activated" : "Deactivated")} {updated.PrintTyp} in Print Type Master",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Print type not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/PrintType/{id}
        [HttpDelete("{id}")]
        [RequirePermission("PRINT_TYPE", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.PrintType,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolvePrintTypeAsync(id)} in Print Type Master",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Print type not found."
                });

            return Ok(new { Message = "Print type deleted successfully." });
        }
    }
}
