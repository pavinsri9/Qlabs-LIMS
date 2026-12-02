using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.FeatureDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FeatureController : BaseController
    {
        private readonly IFeatureService _featureService;

        public FeatureController(IFeatureService featureService)
        {
            _featureService = featureService;
        }

        [HttpGet]
        [RequirePermission("FEATURE", "VIEW")]
        public async Task<IActionResult> GetAll([FromQuery] FeatureFilterDto filter)
        {
            var result = await _featureService.GetAllAsync(filter);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [RequirePermission("FEATURE", "VIEW")]      
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _featureService.GetByIdAsync(id);
            if (result.IsFailed)
            {
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Feature not found" });
            }
            return Ok(result.Value);
        }

        [HttpGet("tree")]
        [RequirePermission("FEATURE", "VIEW")]
        public async Task<IActionResult> GetTree()
        {
            var result = await _featureService.GetFeatureTreeAsync();
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpPost]
        [RequirePermission("FEATURE", "CREATE")]
        public async Task<IActionResult> Create([FromBody] CreateFeatureDto dto)
        {
            if (CurrentUserBioId <= 0)
                return BadRequest(new { Message = "Invalid UserBio_ID" });

            var result = await ExecuteWithAuditAsync(
                AuditScreens.FeatureMaster,
                AuditAction.Create,
                $"Created {dto.Name} ({dto.Code}) in Feature Master",
                () => _featureService.CreateAsync(dto, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Feature successfully created", Data = result.Value });
        }

        [HttpPut("{id}")]
        [RequirePermission("FEATURE", "EDIT")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFeatureDto dto)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.FeatureMaster,
                AuditAction.Update,
                $"Updated {dto.Name} ({dto.Code}) in Feature Master",
                () => _featureService.UpdateAsync(id, dto, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Feature successfully updated", Data = result.Value });
        }

        [HttpDelete("{id}")]
        [RequirePermission("FEATURE", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.FeatureMaster,
                AuditAction.Delete,
                async () => $"Deleted {await AuditTarget.ResolveFeatureAsync(id)} in Feature Master",
                () => _featureService.DeleteAsync(id, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Feature deleted successfully" });
        }

        [HttpGet("my-features")]
        public async Task<IActionResult> GetMyMenu()
        {
            var result = await _featureService.GetMyMenuAsync(CurrentRoleId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpPost("reorder")]
        [RequirePermission("FEATURE", "VIEW")]
        public async Task<IActionResult> Reorder([FromBody] List<ReorderFeatureDto> items)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.FeatureMaster,
                AuditAction.Update,
                $"Reordered {items.Count} features",
                () => _featureService.ReorderFeaturesAsync(items, CurrentUserBioId));

            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Feature order updated successfully" });
        }
    }
}
