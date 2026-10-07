using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.DTOs.ColorFastnessDto;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ColorFastnessController : BaseController
    {
        private readonly IColorFastnessService _service;

        public ColorFastnessController(IColorFastnessService service)
        {
            _service = service;
        }

        // POST /api/ColorFastness
        [HttpPost]
        [RequirePermission("COLOR_FASTNESS", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateColorFastnessDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/ColorFastness/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/ColorFastness
        [HttpGet]
        [RequirePermission("COLOR_FASTNESS", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/ColorFastness/{id}
        [HttpGet("{id}")]
        [RequirePermission("COLOR_FASTNESS", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color fastness not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/ColorFastness/{id}
        [HttpPut("{id}")]
        [RequirePermission("COLOR_FASTNESS", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateColorFastnessDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color fastness not found."
                });
            return Ok(result.Value);
        }

        // PATCH /api/ColorFastness/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("COLOR_FASTNESS", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color fastness not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/ColorFastness/{id}
        [HttpDelete("{id}")]
        [RequirePermission("COLOR_FASTNESS", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Color fastness not found."
                });

            return Ok(new { Message = "Color fastness deleted successfully." });
        }
    }
}