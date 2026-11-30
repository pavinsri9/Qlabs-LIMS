using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerReviewController : BaseController
    {
        private readonly ICustomerReviewService _service;

        public CustomerReviewController(ICustomerReviewService service)
        {
            _service = service;
        }

        [HttpPost]
        [RequirePermission("CUSTOMER_REVIEW", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateCustomerReviewDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.CustomerReview,
                AuditAction.Create,
                $"Created Customer Review '{dto.Review}'",
                () => _service.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new { Message = "Successfully saved" });
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var result = await _service.GetDropdownAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        [HttpGet]
        [RequirePermission("CUSTOMER_REVIEW", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [RequirePermission("CUSTOMER_REVIEW", "VIEW")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message
                              ?? "Customer review not found."
                });

            return Ok(result.Value);
        }

        [HttpPut("{id}")]
        [RequirePermission("CUSTOMER_REVIEW", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerReviewDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.CustomerReview,
                AuditAction.Update,
                $"Updated Customer Review ID {id} ('{dto.Review}')",
                () => _service.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message
                              ?? "Customer review not found."
                });

            return Ok(new { Message = "Successfully updated" });
        }

        // PATCH /api/CustomerReview/{id}/status
        [HttpPatch("{id}/status")]
        [HttpPatch("{id}")]
        [RequirePermission("CUSTOMER_REVIEW", "EDIT")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] Qlabs.Models.DTOs.Common.ToggleStatusDto? dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.CustomerReview,
                AuditAction.Update,
                $"Toggled status for Customer Review ID {id} to {(dto?.IsActive == true ? "Active" : "Inactive")}",
                () => _service.UpdateStatusAsync(id, dto?.IsActive, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Customer review not found."
                });

            return Ok(new { Message = "Status updated successfully", Data = result.Value });
        }

        [HttpDelete("{id}")]
        [RequirePermission("CUSTOMER_REVIEW", "DELETE")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.CustomerReview,
                AuditAction.Delete,
                $"Deleted Customer Review ID {id}",
                () => _service.SoftDeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message
                              ?? "Customer review not found."
                });

            return Ok(new { Message = "Customer review deleted successfully." });
        }
    }
}