using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.DTOs.TestMethodDto;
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
        public async Task<IActionResult> Create([FromBody] CreateTestMethodDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved", Data = result.Value });
        }

        // GET /api/TestMethod?testStandardId=...
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? testStandardId = null)
        {
            var result = await _service.GetAllAsync(testStandardId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestMethod/{id}
        [HttpGet("{id}")]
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestMethodDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });

            return Ok(new { Message = "Successfully updated", Data = result.Value });
        }

        // DELETE /api/TestMethod/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test method not found."
                });

            return Ok(new { Message = "Test method deleted successfully." });
        }
    }
}
