using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.AuditLogDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : BaseController
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs([FromQuery] AuditLogFilterDto filter)
        {
            var result = await _auditLogService.GetPagedLogsAsync(filter);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(new
            {
                items = result.Value.Items,
                totalCount = result.Value.TotalCount,
                pageNumber = filter.PageNumber,
                pageSize = filter.PageSize
            });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportLogs([FromQuery] AuditLogFilterDto filter)
        {
            var result = await _auditLogService.GetExportLogsAsync(filter);
            if (result.IsFailed)
                return BadRequest(result.Errors.Select(e => e.Message));

            return Ok(result.Value);
        }

        [HttpGet("actions")]
        public IActionResult GetActions()
        {
            var actions = Enum.GetValues<AuditAction>()
                .Select(a => new
                {
                    Id = (int)a,
                    Name = a.ToString()
                });

            return Ok(actions);
        }

        [HttpGet("screens")]
        public IActionResult GetScreens()
        {
            var screens = typeof(AuditScreens)
                .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.FlattenHierarchy)
                .Where(fi => fi.IsLiteral && !fi.IsInitOnly)
                .Select(fi => fi.GetRawConstantValue()?.ToString())
                .Where(s => !string.IsNullOrEmpty(s))
                .OrderBy(s => s)
                .ToList();

            return Ok(screens);
        }
    }
}
