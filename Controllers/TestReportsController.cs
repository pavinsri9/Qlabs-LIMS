using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Controllers;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Services.Interface;

namespace Testing_Module.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/test-reports")]
    public class TestReportsController : BaseController
    {
        private readonly IReportService _reportService;

        public TestReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // GET api/test-reports/by-barcode/{barCode}
        [HttpGet("by-barcode/{barCode}")]
        public async Task<IActionResult> GetReportByBarcode(string barCode)
        {
            var result = await _reportService.GetReportByBarcodeAsync(barCode);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // POST api/test-reports (Save Draft = 0 or Submit Pending = 1)
        [HttpPost]
        public async Task<IActionResult> SaveOrSubmitReport([FromBody] CreateOrUpdateTestReportRequestDto dto)
        {
            var result = await _reportService.SaveOrSubmitReportAsync(dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully saved",
                Data = result.Value
            });
        }

        // GET api/test-reports/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReportById(int id)
        {
            var result = await _reportService.GetReportByIdAsync(id);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // PATCH api/test-reports/{id}/status (Approve = 2 or Reject = 3)
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateReportStatus(int id, [FromBody] UpdateTestReportStatusDto dto)
        {
            var result = await _reportService.UpdateReportStatusAsync(id, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully updated status",
                Data = result.Value
            });
        }

        // GET api/test-reports
        [HttpGet]
        public async Task<IActionResult> GetReports([FromQuery] int? status, [FromQuery] int? labLocation)
        {
            var result = await _reportService.GetReportsAsync(status, labLocation);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // DELETE api/test-reports/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var result = await _reportService.DeleteReportAsync(id, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return NoContent();
        }
    }
}
