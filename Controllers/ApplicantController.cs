using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.DTOs.ApplicantDto;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantController : BaseController
    {
        private readonly IApplicantService _service;

        public ApplicantController(IApplicantService service)
        {
            _service = service;
        }

        // POST /api/Applicant
        [HttpPost]
        [RequirePermission("APPLICANT", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateApplicantDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/Applicant/dropdown
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Applicant
        [HttpGet]
        [RequirePermission("APPLICANT", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Applicant/{id}
        [HttpGet("{id}")]
        [RequirePermission("APPLICANT", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Applicant not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/Applicant/{id}
        [HttpPut("{id}")]
        [RequirePermission("APPLICANT", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateApplicantDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Applicant not found."
                });

            return Ok(new { Message = "Successfully updated" });
        }

        // DELETE /api/Applicant/{id}
        [HttpDelete("{id}")]
        [RequirePermission("APPLICANT", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Applicant not found."
                });

            return Ok(new { Message = "Applicant deleted successfully." });
        }
    }
}
