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
    [Route("api/test-report-revisions")]
    public class TestReportRevisionController : BaseController
    {
        private readonly IRevisionReportService _revisionService;

        public TestReportRevisionController(IRevisionReportService revisionService)
        {
            _revisionService = revisionService;
        }

        // GET api/test-report-revisions (List all revision reports)
        [HttpGet]
        [RequirePermission("REVISION", "VIEW")]
        public async Task<IActionResult> GetAll([FromQuery] int? status, [FromQuery] int? labLocationId)
        {
            var result = await _revisionService.GetRevisionsAsync(status, labLocationId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET api/test-report-revisions/eligible-original-reports (Approved reports that do not yet have a revision)
        [HttpGet("eligible-original-reports")]
        [RequirePermission("REVISION", "CREATE")]
        public async Task<IActionResult> GetEligibleOriginalReports()
        {
            var result = await _revisionService.GetEligibleOriginalReportsAsync();
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // POST api/test-report-revisions/create-from-original/{originalReportId}
        [HttpPost("create-from-original/{originalReportId:int}")]
        [RequirePermission("REVISION", "CREATE")]
        public async Task<IActionResult> CreateFromOriginal(int originalReportId)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Create,
                rev => $"Created Revision {rev.TestReportNo ?? rev.BarCode} in Test Result",
                () => _revisionService.CreateRevisionFromOriginalAsync(originalReportId, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to create revision report." });

            return Ok(new
            {
                Message = "Revision report created successfully.",
                Data = result.Value
            });
        }

        // GET api/test-report-revisions/{id}
        [HttpGet("{id:int}")]
        [RequirePermission("REVISION", "VIEW")]
        public async Task<IActionResult> GetById(int id, [FromQuery] bool includeExternal = true)
        {
            var result = await _revisionService.GetRevisionByIdAsync(id, includeExternal);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Revision report not found." });

            return Ok(result.Value);
        }

        // GET api/test-report-revisions/{id}/comparison (Side-by-side original vs revision)
        [HttpGet("{id:int}/comparison")]
        [RequirePermission("REVISION", "VIEW")]
        public async Task<IActionResult> GetComparison(int id)
        {
            var result = await _revisionService.GetRevisionComparisonAsync(id);
            if (result.IsFailed)
                return BadRequest(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to retrieve comparison." });

            return Ok(result.Value);
        }

        // PUT api/test-report-revisions/{id} (Save / Update cells)
        [HttpPut("{id:int}")]
        [RequirePermission("REVISION", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateOrUpdateTestReportRequestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Update,
                rev => $"Updated Revision {rev.TestReportNo ?? rev.BarCode} in Test Result ({rev.StatusText})",
                () => _revisionService.UpdateRevisionReportAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully updated revision report",
                Data = result.Value
            });
        }

        // PATCH api/test-report-revisions/{id}/check
        [HttpPatch("{id:int}/check")]
        [RequirePermission("REVISION", "CHECK")]
        public async Task<IActionResult> Check(int id, [FromBody] CheckTestReportDto? dto = null)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Checked,
                rev => $"Checked Revision {rev.TestReportNo ?? rev.BarCode} in Test Result",
                () => _revisionService.CheckRevisionAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully checked revision report",
                Data = result.Value
            });
        }

        // PATCH api/test-report-revisions/{id}/approve
        [HttpPatch("{id:int}/approve")]
        [RequirePermission("REVISION", "APPROVE")]
        public async Task<IActionResult> Approve(int id, [FromBody] ApproveTestReportDto? dto = null)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Approve,
                rev => $"Approved Revision {rev.TestReportNo ?? rev.BarCode} in Test Result",
                () => _revisionService.ApproveRevisionAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully approved revision report",
                Data = result.Value
            });
        }

        // PATCH api/test-report-revisions/{id}/reject
        [HttpPatch("{id:int}/reject")]
        [RequirePermission("REVISION", "REJECT")]
        public async Task<IActionResult> Reject(int id, [FromBody] RejectTestReportDto? dto = null)
        {
            var remarks = !string.IsNullOrWhiteSpace(dto?.Remarks) ? $" (Remarks: {dto.Remarks})" : string.Empty;
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Reject,
                rev => $"Rejected Revision {rev.TestReportNo ?? rev.BarCode} in Test Result{remarks}",
                () => _revisionService.RejectRevisionAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully rejected revision report",
                Data = result.Value
            });
        }

        // DELETE api/test-report-revisions/{id}
        [HttpDelete("{id:int}")]
        [RequirePermission("REVISION", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Delete,
                async () => $"Deleted Revision {await AuditTarget.ResolveTestReportAsync(id)} in Test Result",
                () => _revisionService.DeleteRevisionAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Revision report not found." });

            return NoContent();
        }
    }
}
