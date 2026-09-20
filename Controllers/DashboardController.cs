using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : BaseController
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        /// <summary>
        /// GET /api/Dashboard/summary?from=2026-09-01&amp;to=2026-09-17
        /// Returns aggregated dashboard data for the given date range.
        /// Defaults to today if no range is supplied.
        /// </summary>
        [HttpGet("summary")]
        [RequirePermission("DASHBOARD_DEFAULT", "VIEW")]
        public async Task<IActionResult> GetSummary(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            try
            {
                var result = await _service.GetSummaryAsync(from, to);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Dashboard query failed: {ex.Message}" });
            }
        }
    }
}
