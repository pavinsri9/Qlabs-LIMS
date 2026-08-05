using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.DTOs.UnitMasterDto;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UnitMasterController : BaseController
    {
        private readonly IUnitMasterService _service;

        public UnitMasterController(IUnitMasterService service)
        {
            _service = service;
        }

        // POST /api/UnitMaster
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUnitMasterDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/UnitMaster
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/UnitMaster/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Unit not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/UnitMaster/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUnitMasterDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Unit not found."
                });

            return Ok(result.Value);
        }

        // DELETE /api/UnitMaster/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Unit not found."
                });

            return Ok(new { Message = "Unit deleted successfully." });
        }
    }
}
