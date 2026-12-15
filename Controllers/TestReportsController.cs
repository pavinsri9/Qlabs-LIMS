using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Controllers;
using Qlabs.Models.Common;
using Qlabs.Models.Enums;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Services.Interface;

namespace Testing_Module.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/test-reports")]
    public class TestReportsController : BaseController
    {
        private readonly IReportService _reportService;

        public TestReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // GET api/test-reports/by-barcode?barcode=...&testRequestId=...&reportId=...&includeExternal=true
        [HttpGet("by-barcode")]
        [RequirePermission("TEST_RESULT", "VIEW")]
        public async Task<IActionResult> GetReportByBarcode(
            [FromQuery] string? barcode = null,
            [FromQuery] int? testRequestId = null,
            [FromQuery] int? reportId = null,
            [FromQuery] bool includeExternal = true)
        {
            if (string.IsNullOrWhiteSpace(barcode) && (!testRequestId.HasValue || testRequestId.Value <= 0) && (!reportId.HasValue || reportId.Value <= 0))
                return BadRequest(new { Message = "Either barcode, testRequestId, or reportId must be provided." });

            var result = await _reportService.GetReportByBarcodeOrRequestIdAsync(barcode, testRequestId, reportId, includeExternal);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // GET api/test-reports/external-details?barcode=...&testRequestId=...&reportId=...
        [HttpGet("external-details")]
        [RequirePermission("TEST_RESULT", "VIEW")]
        public async Task<IActionResult> GetReportExternalDetails(
            [FromQuery] string? barcode = null,
            [FromQuery] int? testRequestId = null,
            [FromQuery] int? reportId = null)
        {
            if (string.IsNullOrWhiteSpace(barcode) && (!testRequestId.HasValue || testRequestId.Value <= 0) && (!reportId.HasValue || reportId.Value <= 0))
                return BadRequest(new { Message = "Either barcode, testRequestId, or reportId must be provided." });

            var result = await _reportService.GetReportExternalDetailsAsync(barcode, testRequestId, reportId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test request not found." });

            return Ok(result.Value);
        }

        // POST api/test-reports (Save Draft = 0 or Submit Pending = 1)
        [HttpPost]
        [RequirePermission("TEST_RESULT", "CREATE")]
        public async Task<IActionResult> SaveOrSubmitReport([FromBody] CreateOrUpdateTestReportRequestDto dto)
        {
            var isUpdate = dto.ReportId.HasValue && dto.ReportId.Value > 0;
            var action = isUpdate ? AuditAction.Update : AuditAction.Create;
            var actionVerb = isUpdate ? "Updated" : "Created";
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                action,
                report => $"{actionVerb} {report.TestReportNo ?? report.BarCode} in Test Result ({report.StatusText})",
                () => _reportService.SaveOrSubmitReportAsync(dto, CurrentUserBioId));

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
        public async Task<IActionResult> GetReportById(int id, [FromQuery] bool includeExternal = true)
        {
            var result = await _reportService.GetReportByIdAsync(id, includeExternal);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return Ok(result.Value);
        }

        // GET api/test-reports/{id}/print
        [HttpGet("{id:int}/print")]
        [RequirePermission("TEST_RESULT", "PRINT")]
        public async Task<IActionResult> GetReportForPrint(int id, [FromQuery] bool download = false)
        {
            var result = await _reportService.GetReportForPrintAsync(id);
            if (result.IsFailed)
                return BadRequest(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report could not be retrieved for printing." });

            var reportNo = result.Value.TestReportNo ?? result.Value.BarCode;
            var auditAction = download ? AuditAction.Download : AuditAction.Print;
            var auditVerb = download ? "Downloaded" : "Printed";
            await LogDirectAsync(AuditScreens.TestResult, auditAction, $"{auditVerb} {reportNo} Test Report");

            return Ok(result.Value);
        }

        // PATCH api/test-reports/{id}/check
        [HttpPatch("{id:int}/check")]
        [RequirePermission("TEST_RESULT", "CHECK")]
        public async Task<IActionResult> CheckReport(int id, [FromBody] CheckTestReportDto? dto = null)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Checked,
                report => $"Checked {report.TestReportNo ?? report.BarCode} in Test Result",
                () => _reportService.CheckReportAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully checked test report",
                Data = result.Value
            });
        }

        // PATCH api/test-reports/{id}/approve
        [HttpPatch("{id:int}/approve")]
        [RequirePermission("TEST_RESULT", "APPROVE")]
        public async Task<IActionResult> ApproveReport(int id, [FromBody] ApproveTestReportDto? dto = null)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Approve,
                report => $"Approved {report.TestReportNo ?? report.BarCode} in Test Result",
                () => _reportService.ApproveReportAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully approved test report",
                Data = result.Value
            });
        }

        // PATCH api/test-reports/{id}/reject
        [HttpPatch("{id:int}/reject")]
        [RequirePermission("TEST_RESULT", "REJECT")]
        public async Task<IActionResult> RejectReport(int id, [FromBody] RejectTestReportDto? dto = null)
        {
            var remarks = !string.IsNullOrWhiteSpace(dto?.Remarks) ? $" (Remarks: {dto.Remarks})" : string.Empty;
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Reject,
                report => $"Rejected {report.TestReportNo ?? report.BarCode} in Test Result{remarks}",
                () => _reportService.RejectReportAsync(id, dto, CurrentUserBioId));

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
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveTestReportAsync(id)} in Test Result",
                () => _reportService.DeleteReportAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Test report not found." });

            return NoContent();
        }

        // ================================================================== //
        //  SECONDARY COLUMNS ENDPOINTS
        // ================================================================== //

        // POST api/test-reports/{reportId}/sections/{sectionId}/columns
        [HttpPost("{reportId:int}/sections/{sectionId:int}/columns")]
        [RequirePermission("REPORT_COLUMN", "CREATE")]
        public async Task<IActionResult> AddSecondaryColumn(int reportId, int sectionId, [FromBody] AddSecondaryColumnDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Create,
                async col => $"Added column '{col.Name}' to {await AuditTarget.ResolveTestReportAsync(reportId)} in Test Result",
                () => _reportService.AddSecondaryColumnAsync(reportId, sectionId, dto, CurrentUserBioId));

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
        [RequirePermission("REPORT_COLUMN", "EDIT")]
        public async Task<IActionResult> UpdateReportColumn(int reportId, int sectionId, int columnId, [FromBody] UpdateReportColumnDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Update,
                async col => $"Updated column '{col.Name}' in {await AuditTarget.ResolveTestReportAsync(reportId)} in Test Result",
                () => _reportService.UpdateReportColumnAsync(reportId, sectionId, columnId, dto, CurrentUserBioId));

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
        [RequirePermission("REPORT_COLUMN", "DELETE")]
        public async Task<IActionResult> DeleteReportColumn(int reportId, int sectionId, int columnId)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Delete,
                async () => $"Deleted column {await AuditTarget.ResolveReportColumnAsync(reportId, columnId)} in Test Result",
                () => _reportService.DeleteReportColumnAsync(reportId, sectionId, columnId, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Report column not found." });

            return NoContent();
        }

        // ================================================================== //
        //  SECONDARY ROWS ENDPOINTS
        // ================================================================== //

        // POST api/test-reports/{reportId}/sections/{sectionId}/rows
        [HttpPost("{reportId:int}/sections/{sectionId:int}/rows")]
        [RequirePermission("REPORT_ROW", "CREATE")]
        public async Task<IActionResult> AddSecondaryRow(int reportId, int sectionId, [FromBody] AddSecondaryRowDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Create,
                async row => $"Added row '{row.Name}' to {await AuditTarget.ResolveTestReportAsync(reportId)} in Test Result",
                () => _reportService.AddSecondaryRowAsync(reportId, sectionId, dto, CurrentUserBioId));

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
        [RequirePermission("REPORT_ROW", "EDIT")]
        public async Task<IActionResult> UpdateReportRow(int reportId, int sectionId, int rowId, [FromBody] UpdateReportRowDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Update,
                async row => $"Updated row '{row.Name}' in {await AuditTarget.ResolveTestReportAsync(reportId)} in Test Result",
                () => _reportService.UpdateReportRowAsync(reportId, sectionId, rowId, dto, CurrentUserBioId));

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
        [RequirePermission("REPORT_ROW", "DELETE")]
        public async Task<IActionResult> DeleteReportRow(int reportId, int sectionId, int rowId)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Delete,
                async () => $"Deleted row {await AuditTarget.ResolveReportRowAsync(reportId, rowId)} in Test Result",
                () => _reportService.DeleteReportRowAsync(reportId, sectionId, rowId, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Report row not found." });

            return NoContent();
        }
    }
}
