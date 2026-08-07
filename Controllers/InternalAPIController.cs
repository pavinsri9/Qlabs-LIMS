using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Qlabs.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Internal Api")]
    public class InternalAPIController : BaseController
    {
        private readonly IInternalAPIService _InternalAPIService;

        public InternalAPIController(IInternalAPIService InternalAPIService)
        {
            _InternalAPIService = InternalAPIService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _InternalAPIService.GetDepartmentsAsync();

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Department service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("JobNumber")]
        public async Task<IActionResult> GetJobDetails([FromQuery] string jobNumber)
        {
            if (string.IsNullOrWhiteSpace(jobNumber))
                return BadRequest(new { Message = "Job number parameter is required." });

            var result = await _InternalAPIService.GetJobNumberAsync(jobNumber);

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Job number service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("BatchNo")]
        public async Task<IActionResult> GetBatchNo()
        {
            var result = await _InternalAPIService.GetBatchNoAsync();

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Batch jobs service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }
    }
}
