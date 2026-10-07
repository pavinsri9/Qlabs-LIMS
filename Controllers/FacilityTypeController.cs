using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.DTOs.FacilityTypeDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FacilityTypeController : BaseController
    {
        private readonly IFacilityTypeService _service;

        public FacilityTypeController(IFacilityTypeService service)
        {
            _service = service;
        }

        // GET /api/FacilityType/facilities
        [HttpGet("facilities")]
        [AllowAnonymous]
        public IActionResult GetFacilities()
        {
            var facilities = Enum.GetValues<Facility>()
                .Select(f => new
                {
                    Value = f.ToString(),
                    Label = char.ToUpper(f.ToString()[0]) + f.ToString().Substring(1),
                    Id = (int)f
                })
                .ToList();

            return Ok(facilities);
        }

        // POST /api/FacilityType
        [HttpPost]
        [RequirePermission("FACILITY_TYPE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateFacilityTypeDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/FacilityType/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/FacilityType
        [HttpGet]
        [RequirePermission("FACILITY_TYPE", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/FacilityType/{id}
        [HttpGet("{id}")]
        [RequirePermission("FACILITY_TYPE", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Facility type not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/FacilityType/{id}
        [HttpPut("{id}")]
        [RequirePermission("FACILITY_TYPE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFacilityTypeDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Facility type not found."
                });

            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // PATCH /api/FacilityType/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("FACILITY_TYPE", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Facility type not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        // DELETE /api/FacilityType/{id}
        [HttpDelete("{id}")]
        [RequirePermission("FACILITY_TYPE", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Facility type not found."
                });

            return Ok(new { Message = "Facility type deleted successfully." });
        }
    }
}
