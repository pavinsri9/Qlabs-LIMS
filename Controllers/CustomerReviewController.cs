using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.DTOs.CustomerReviewDto;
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

        // ------------------------------------------------------------------ //
        //  POST /api/CustomerReview
        // ------------------------------------------------------------------ //
        /// <summary>
        /// Create a new Customer Review.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerReviewDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserBioId);

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // ------------------------------------------------------------------ //
        //  GET /api/CustomerReview
        // ------------------------------------------------------------------ //
        /// <summary>
        /// Get all Customer Reviews.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        // ------------------------------------------------------------------ //
        //  GET /api/CustomerReview/{id}
        // ------------------------------------------------------------------ //
        /// <summary>
        /// Get a Customer Review by Id.
        /// </summary>
        [HttpGet("{id}")]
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

        // ------------------------------------------------------------------ //
        //  PUT /api/CustomerReview/{id}
        // ------------------------------------------------------------------ //
        /// <summary>
        /// Update a Customer Review.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerReviewDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserBioId);

            if (result.IsFailed)
                return NotFound(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message
                              ?? "Customer review not found."
                });

            return Ok(result.Value);
        }

        // ------------------------------------------------------------------ //
        //  DELETE /api/CustomerReview/{id}
        // ------------------------------------------------------------------ //
        /// <summary>
        /// Soft-delete a Customer Review.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, CurrentUserBioId);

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