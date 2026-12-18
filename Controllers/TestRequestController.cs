using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestRequestController : BaseController
    {
        private readonly ITestRequestService _service;

        public TestRequestController(ITestRequestService service)
        {
            _service = service;
        }

        // POST /api/TestRequest
        [HttpPost]
        [RequirePermission("TEST_REQUEST", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateTestRequestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestRequest,
                AuditAction.Create,
                req => $"Created {(!string.IsNullOrWhiteSpace(req.TestReportNo) ? req.TestReportNo : req.BarCode)} in Test Request",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                Message = "Successfully saved",
                TestRequestId = result.Value.TestRequestId,
                TestRequestNo = !string.IsNullOrWhiteSpace(result.Value.TestReportNo) ? result.Value.TestReportNo : result.Value.BarCode,
                TestReportNo = result.Value.TestReportNo
            });
        }

        // GET /api/TestRequest
        [HttpGet]
        [RequirePermission("TEST_REQUEST", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestRequest/test-report-numbers
        [HttpGet("test-report-numbers")]
        [HttpGet("report-numbers")]
        [RequirePermission("TEST_REQUEST", "VIEW")]
        public async Task<IActionResult> GetTestReportNumbers()
        {
            var result = await _service.GetAllTestReportNumbersAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // GET /api/TestRequest/{id}
        [HttpGet("{id}")]
        [RequirePermission("TEST_REQUEST", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Test request not found."
                });

            return Ok(result.Value);
        }

        // PUT /api/TestRequest/{id}
        [HttpPut("{id}")]
        [RequirePermission("TEST_REQUEST", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestRequestDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestRequest,
                AuditAction.Update,
                req => $"Updated {(!string.IsNullOrWhiteSpace(req.TestReportNo) ? req.TestReportNo : req.BarCode)} in Test Request",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to update test request."
                });

            return Ok(new
            {
                Message = "Successfully updated",
                TestRequestId = result.Value.TestRequestId,
                TestRequestNo = !string.IsNullOrWhiteSpace(result.Value.TestReportNo) ? result.Value.TestReportNo : result.Value.BarCode,
                TestReportNo = result.Value.TestReportNo
            });
        }

        // PUT /api/TestRequest/{id}/status
        [HttpPut("{id}/status")]
        [RequirePermission("TEST_REQUEST", "EDIT")]
        public async Task<IActionResult> UpdateStatus(int id, TestRequestStatus status)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestRequest,
                AuditAction.Update,
                req => $"Updated {(!string.IsNullOrWhiteSpace(req.TestReportNo) ? req.TestReportNo : req.BarCode)} status to {status} in Test Request",
                () => _service.UpdateStatusAsync(id, status, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to update test request status."
                });

            return Ok(new
            {
                Message = "Successfully updated",
                TestRequestId = result.Value.TestRequestId,
                TestRequestNo = !string.IsNullOrWhiteSpace(result.Value.TestReportNo) ? result.Value.TestReportNo : result.Value.BarCode,
                TestReportNo = result.Value.TestReportNo
            });
        }

        // DELETE /api/TestRequest/{id}
        [HttpDelete("{id}")]
        [RequirePermission("TEST_REQUEST", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.TestRequest,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveTestRequestAsync(id)} in Test Request",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to delete test request."
                });

            return Ok(new { Message = "Test request soft-deleted successfully." });
        }
    }
}
