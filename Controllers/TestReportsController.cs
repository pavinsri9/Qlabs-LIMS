using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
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

        // GET api/test-reports/by-barcode?barcode=...&testRequestId=...
        [HttpGet("by-barcode")]
        [RequirePermission("TEST_RESULT", "VIEW")]
        public async Task<IActionResult> GetReportByBarcode(
            [FromQuery] string? barcode = null,
            [FromQuery] int? testRequestId = null)
        {
            if (string.IsNullOrWhiteSpace(barcode) && (!testRequestId.HasValue || testRequestId.Value <= 0))
                return BadRequest(new { Message = "Either barcode or testRequestId must be provided." });

            var result = await _reportService.GetReportByBarcodeOrRequestIdAsync(barcode, testRequestId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // POST api/test-reports (Save Draft = 0 or Submit Pending = 1)
        [HttpPost]
        [RequirePermission("TEST_RESULT", "CREATE")]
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
        [RequirePermission("TEST_RESULT", "VIEW")]
        public async Task<IActionResult> GetReportById(int id)
        {
            var result = await _reportService.GetReportByIdAsync(id);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // PATCH api/test-reports/{id}/status (Approve = 2 or Reject = 3)
        [HttpPatch("{id:int}/status")]
        [RequirePermission("TEST_RESULT", "APPROVE")]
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

        // PATCH api/test-reports/{id}/reject
        // POST  api/test-reports/{id}/reject
        [HttpPatch("{id:int}/reject")]
        [HttpPost("{id:int}/reject")]
        [RequirePermission("TEST_RESULT", "REJECT")]
        public async Task<IActionResult> RejectReport(int id, [FromBody] RejectTestReportDto? dto = null)
        {
            var result = await _reportService.RejectReportAsync(id, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully rejected test report",
                Data = result.Value
            });
        }

        // GET api/test-reports
        [HttpGet]
        [RequirePermission("TEST_RESULT", "VIEW")]
        public async Task<IActionResult> GetReports([FromQuery] int? status, [FromQuery] int? labLocationId)
        {
            var result = await _reportService.GetReportsAsync(status, labLocationId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // DELETE api/test-reports/{id}
        [HttpDelete("{id:int}")]
        [RequirePermission("TEST_RESULT", "DELETE")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var result = await _reportService.DeleteReportAsync(id, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return NoContent();
        }

        // ================================================================== //
        //  SECONDARY COLUMNS ENDPOINTS
        // ================================================================== //

        // POST api/test-reports/{reportId}/sections/{sectionId}/columns
        [HttpPost("{reportId:int}/sections/{sectionId:int}/columns")]

        public async Task<IActionResult> AddSecondaryColumn(int reportId, int sectionId, [FromBody] AddSecondaryColumnDto dto)
        {
            var result = await _reportService.AddSecondaryColumnAsync(reportId, sectionId, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully saved",
                Data = result.Value
            });
        }

        // PUT api/test-reports/{reportId}/sections/{sectionId}/columns/{columnId}
        [HttpPut("{reportId:int}/sections/{sectionId:int}/columns/{columnId:int}")]
        public async Task<IActionResult> UpdateReportColumn(int reportId, int sectionId, int columnId, [FromBody] UpdateReportColumnDto dto)
        {
            var result = await _reportService.UpdateReportColumnAsync(reportId, sectionId, columnId, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully updated",
                Data = result.Value
            });
        }

        // DELETE api/test-reports/{reportId}/sections/{sectionId}/columns/{columnId}
        [HttpDelete("{reportId:int}/sections/{sectionId:int}/columns/{columnId:int}")]
        public async Task<IActionResult> DeleteReportColumn(int reportId, int sectionId, int columnId)
        {
            var result = await _reportService.DeleteReportColumnAsync(reportId, sectionId, columnId, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Report column not found." });

            return NoContent();
        }

        // ================================================================== //
        //  SECONDARY ROWS ENDPOINTS
        // ================================================================== //

        // POST api/test-reports/{reportId}/sections/{sectionId}/rows
        [HttpPost("{reportId:int}/sections/{sectionId:int}/rows")]
        public async Task<IActionResult> AddSecondaryRow(int reportId, int sectionId, [FromBody] AddSecondaryRowDto dto)
        {
            var result = await _reportService.AddSecondaryRowAsync(reportId, sectionId, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully saved",
                Data = result.Value
            });
        }

        // PUT api/test-reports/{reportId}/sections/{sectionId}/rows/{rowId}
        [HttpPut("{reportId:int}/sections/{sectionId:int}/rows/{rowId:int}")]
        public async Task<IActionResult> UpdateReportRow(int reportId, int sectionId, int rowId, [FromBody] UpdateReportRowDto dto)
        {
            var result = await _reportService.UpdateReportRowAsync(reportId, sectionId, rowId, dto, CurrentUserBioId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully updated",
                Data = result.Value
            });
        }

        // DELETE api/test-reports/{reportId}/sections/{sectionId}/rows/{rowId}
        [HttpDelete("{reportId:int}/sections/{sectionId:int}/rows/{rowId:int}")]
        public async Task<IActionResult> DeleteReportRow(int reportId, int sectionId, int rowId)
        {
            var result = await _reportService.DeleteReportRowAsync(reportId, sectionId, rowId, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Report row not found." });

            return NoContent();
        }
    }
}
