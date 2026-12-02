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
    [Route("api/test-reports/{reportId:int}/sample-details")]
    public class SampleDetailsController : BaseController
    {
        private readonly ISampleDetailsService _service;

        public SampleDetailsController(ISampleDetailsService service)
        {
            _service = service;
        }

        // GET api/test-reports/{reportId}/sample-details
        [HttpGet]
        [RequirePermission("SAMPLE_DETAILS", "VIEW")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var result = await _service.GetByReportIdAsync(reportId);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // POST api/test-reports/{reportId}/sample-details/bulk-save
        [HttpPost("bulk-save")]
        [RequirePermission("SAMPLE_DETAILS", "EDIT")]
        public async Task<IActionResult> BulkSave(int reportId, [FromBody] BulkSaveSampleDetailsRequestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Update,
                async _ => $"Updated Sample Details for {await AuditTarget.ResolveTestReportAsync(reportId)} ({dto.Items.Count} fields)",
                () => _service.BulkSaveAsync(reportId, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Sample details saved successfully",
                Data = result.Value
            });
        }

        // DELETE api/test-reports/{reportId}/sample-details/{id}
        [HttpDelete("{id:int}")]
        [RequirePermission("SAMPLE_DETAILS", "DELETE")]
        public async Task<IActionResult> Delete(int reportId, int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestResult,
                AuditAction.Delete,
                async () => $"Deleted Sample Detail {await AuditTarget.ResolveSampleDetailAsync(reportId, id)} in Test Result",
                () => _service.DeleteAsync(reportId, id, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Sample detail deleted successfully" });
        }
    }
}

