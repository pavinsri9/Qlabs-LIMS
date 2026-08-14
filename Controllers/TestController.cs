using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.DTOs.TestDto;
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
        public async Task<IActionResult> Create([FromBody] CreateTestDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        // GET /api/Test
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/Test/{id}
        [HttpGet("{id}")]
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });

            return Ok(new { Message = "Successfully updated" });
        }

        // DELETE /api/Test/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test not found."
                });

            return Ok(new { Message = "Test deleted successfully." });
        }
    }
}
