using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Qlabs.Controllers
{
    [Authorize]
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

        [HttpGet("get-order-sheet-jobno-qlab")]
        public async Task<IActionResult> GetOrderSheetJobNoList()
        {
            var result = await _InternalAPIService.GetOrderSheetJobNoListAsync();

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "JobNo list service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("get-order-sheet-fabric-name-list")]
        public async Task<IActionResult> GetFabricDetails([FromQuery] string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
                return BadRequest(new { Message = "Job ID parameter (JobId) is required." });

            var result = await _InternalAPIService.GetFabricDetailsAsync(jobId);

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Fabric details service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("get-order-sheet-ordercombo-color-name")]
        public async Task<IActionResult> GetOrderCombo(
            [FromQuery] string? jobId,
            [FromQuery] string? jobNoId,
            [FromQuery] string? fabricId)
        {
            var result = await _InternalAPIService.GetOrderComboAsync(jobId ?? "", jobNoId ?? "", fabricId ?? "");

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Order combo service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("User-name")]
        [HttpGet("GetUserName")]
        public async Task<IActionResult> GetUserName([FromQuery] int? userBioId, [FromQuery] int? BioId, [FromQuery] int? bioId)
        {
            int targetBioId = (userBioId.HasValue && userBioId.Value > 0) ? userBioId.Value
                : (BioId.HasValue && BioId.Value > 0) ? BioId.Value
                : (bioId.HasValue && bioId.Value > 0) ? bioId.Value : 0;

            if (targetBioId <= 0)
            {
                return BadRequest(new { Message = "A valid positive Bio ID is required." });
            }

            var result = await _InternalAPIService.GetNameByBioIdAsync(targetBioId);

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable", StringComparison.OrdinalIgnoreCase)))
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "UserName Service is currently unavailable" });
                return BadRequest(result.Errors.Select(x => x.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("getall-concern-details")]
        public async Task<IActionResult> GetAllConcernDetails()
        {
            var result = await _InternalAPIService.GetConcernDetailsAsync();

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Concern details service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("getall-concern-address")]
        public async Task<IActionResult> GetAllConcernAddress(
            [FromQuery] int? concernId,
            [FromQuery] int? concernAddressId
        )
        {
            var result = await _InternalAPIService.GetConcernAddressAsync(concernId,concernAddressId);

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable")))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "Concern address service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [HttpGet("get-washcare-images")]
        public async Task<IActionResult> GetWashCareImages([FromQuery] string jobNo)
        {
            if (string.IsNullOrWhiteSpace(jobNo))
                return BadRequest(new { Message = "JobNo parameter is required." });

            var result = await _InternalAPIService.GetWashCareImagesByJobNoAsync(jobNo.Trim());

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable", StringComparison.OrdinalIgnoreCase)))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "WashCare image service is currently unavailable" });
                }
                return BadRequest(result.Errors.Select(e => e.Message));
            }

            return Ok(result.Value);
        }

        [AllowAnonymous]
        [HttpGet("view-washcare-image")]
        public async Task<IActionResult> ViewWashCareImage([FromQuery] string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest(new { Message = "FileName parameter is required." });

            var result = await _InternalAPIService.GetWashCareImageFileAsync(fileName.Trim());

            if (result.IsFailed)
            {
                if (result.Errors.Any(e => e.Message.Contains("unavailable", StringComparison.OrdinalIgnoreCase)))
                {
                    return StatusCode(503, new { Message = result.Errors.FirstOrDefault()?.Message ?? "FTP service is currently unavailable" });
                }
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Image file not found" });
            }

            var safeName = System.IO.Path.GetFileName(fileName);
            Response.Headers.Append("Content-Disposition", $"inline; filename=\"{safeName}\"");
            Response.Headers.Append("Cache-Control", "public, max-age=86400");

            return File(result.Value.Data, result.Value.ContentType);
        }
    }
}

