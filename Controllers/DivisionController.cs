using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.DivisionDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DivisionController : BaseController
    {
        private readonly IDivisionService _service;

        public DivisionController(IDivisionService service)
        {
            _service = service;
        }

        // GET /api/Division/categories (also alias /facilities)
        [HttpGet("categories")]
        [HttpGet("facilities")]
        [HttpGet("divisions")]
        [AllowAnonymous]
        public IActionResult GetCategories()
        {
            var categories = Enum.GetValues<DivisionCategory>()
                .Select(f => new
                {
                    Value = f.ToString(),
                    Label = char.ToUpper(f.ToString()[0]) + f.ToString().Substring(1),
                    Id = (int)f
                })
                .ToList();

            return Ok(categories);
        }

        // POST /api/Division
        [HttpPost]
        [RequirePermission("DIVISION", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateDivisionDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Division,
                AuditAction.Create,
                $"Created Division '{dto.Name}' (Category: {dto.Category})",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/Division/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Division
        [HttpGet]
        [RequirePermission("DIVISION", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Division/{id}
        [HttpGet("{id}")]
        [RequirePermission("DIVISION", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Division not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/Division/{id}
        [HttpPut("{id}")]
        [RequirePermission("DIVISION", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDivisionDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Division,
                AuditAction.Update,
                $"Updated Division ID {id} ('{dto.Name}')",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Division not found."
                });

            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // PATCH /api/Division/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("DIVISION", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Division,
                AuditAction.Update,
                $"Toggled status for Division ID {id} to {(dto?.IsActive == true ? "Active" : "Inactive")}",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Division not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/Division/{id}
        [HttpDelete("{id}")]
        [RequirePermission("DIVISION", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Division,
                AuditAction.Delete,
                $"Deleted Division ID {id}",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Division not found."
                });

            return Ok(new { Message = "Division deleted successfully." });
        }
    }
}
