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

    }
}
