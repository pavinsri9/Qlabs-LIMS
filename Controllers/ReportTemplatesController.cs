using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Controllers;
using Qlabs.Models.Common;
using Qlabs.Models.Enums;
using Testing_Module.Models.DTOs.ReportTemplateDto;
using Testing_Module.Services.Interface;

namespace Testing_Module.Controllers;

[Authorize]
[ApiController]
[Route("api/report-templates")]
public class ReportTemplatesController : BaseController
{
    private readonly ITemplateService _templateService;

    public ReportTemplatesController(ITemplateService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    [RequirePermission("REPORT_TEMPLETE", "VIEW")]
    public async Task<ActionResult<List<ReportTemplateSummaryDto>>> GetTemplates([FromQuery] bool? isActive)
    {
        var templates = await _templateService.GetTemplatesAsync(isActive);
        return Ok(templates);
    }

    [HttpGet("{id:int}")]
    [RequirePermission("REPORT_TEMPLETE", "VIEW")]
    public async Task<ActionResult<ReportTemplateDetailDto>> GetTemplateById(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        return Ok(template);
    }

    [HttpPost]
    [RequirePermission("REPORT_TEMPLETE", "CREATE")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTemplateDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Create,
            $"Created {dto.Name} in Report Template",
            async () =>
            {
                var template = await _templateService.CreateTemplateAsync(dto);
                return Result.Ok(template);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully saved", Data = result.Value });
    }

    [HttpPut("{id:int}")]
    [RequirePermission("REPORT_TEMPLETE", "EDIT")]
    public async Task<IActionResult> UpdateTemplate(int id, [FromBody] UpdateTemplateDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Update,
            $"Updated {dto.Name} in Report Template",
            async () =>
            {
                var template = await _templateService.UpdateTemplateAsync(id, dto);
                return Result.Ok(template);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully updated", Data = result.Value });
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("REPORT_TEMPLETE", "DELETE")]
    public async Task<IActionResult> SoftDeleteTemplate(int id)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Delete,
            async () => $"Deleted {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                await _templateService.SoftDeleteTemplateAsync(id);
                return Result.Ok();
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return NoContent();
    }

    // Column Management
    [HttpPost("{id:int}/columns")]
    [RequirePermission("TEMPLATE_COLUMN", "CREATE")]
    public async Task<IActionResult> AddColumn(int id, [FromBody] CreateTemplateColumnDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Create,
            async col => $"Added column '{col.Name}' to {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                var col = await _templateService.AddColumnAsync(id, dto);
                return Result.Ok(col);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully saved", Data = result.Value });
    }

    [HttpPut("{id:int}/columns/{columnId:int}")]
    [RequirePermission("TEMPLATE_COLUMN", "EDIT")]
    public async Task<IActionResult> UpdateColumn(int id, int columnId, [FromBody] UpdateTemplateColumnDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Update,
            async col => $"Updated column '{col.Name}' in {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                var col = await _templateService.UpdateColumnAsync(id, columnId, dto);
                return Result.Ok(col);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully updated", Data = result.Value });
    }

    [HttpDelete("{id:int}/columns/{columnId:int}")]
    [RequirePermission("TEMPLATE_COLUMN", "DELETE")]
    public async Task<IActionResult> DeleteColumn(int id, int columnId)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Delete,
            async () => $"Deleted column {await AuditTarget.ResolveTemplateColumnAsync(id, columnId)} in Report Template",
            async () =>
            {
                await _templateService.DeleteColumnAsync(id, columnId);
                return Result.Ok();
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return NoContent();
    }

    [HttpPut("{id:int}/columns/reorder")]
    [RequirePermission("TEMPLATE_COLUMN", "EDIT")]
    public async Task<IActionResult> ReorderColumns(int id, [FromBody] List<ReorderItemDto> items)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Update,
            async () => $"Reordered {items.Count} columns in {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                await _templateService.ReorderColumnsAsync(id, items);
                return Result.Ok();
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully updated" });
    }

    // Row Management
    [HttpPost("{id:int}/rows")]
    [RequirePermission("TEMPLATE_ROW", "CREATE")]
    public async Task<IActionResult> AddRow(int id, [FromBody] CreateTemplateRowDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Create,
            async row => $"Added row '{row.Name}' to {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                var row = await _templateService.AddRowAsync(id, dto);
                return Result.Ok(row);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully saved", Data = result.Value });
    }

    [HttpPut("{id:int}/rows/{rowId:int}")]
    [RequirePermission("TEMPLATE_ROW", "EDIT")]
    public async Task<IActionResult> UpdateRow(int id, int rowId, [FromBody] UpdateTemplateRowDto dto)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Update,
            async row => $"Updated row '{row.Name}' in {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                var row = await _templateService.UpdateRowAsync(id, rowId, dto);
                return Result.Ok(row);
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully updated", Data = result.Value });
    }

    [HttpDelete("{id:int}/rows/{rowId:int}")]
    [RequirePermission("TEMPLATE_ROW", "DELETE")]
    public async Task<IActionResult> DeleteRow(int id, int rowId)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Delete,
            async () => $"Deleted row {await AuditTarget.ResolveTemplateRowAsync(id, rowId)} in Report Template",
            async () =>
            {
                await _templateService.DeleteRowAsync(id, rowId);
                return Result.Ok();
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return NoContent();
    }

    [HttpPut("{id:int}/rows/reorder")]
    [RequirePermission("TEMPLATE_ROW", "EDIT")]
    public async Task<IActionResult> ReorderRows(int id, [FromBody] List<ReorderItemDto> items)
    {
        var result = await ExecuteWithAuditAsync(
            AuditScreens.ReportTemplate,
            AuditAction.Update,
            async () => $"Reordered {items.Count} rows in {await AuditTarget.ResolveReportTemplateAsync(id)} in Report Template",
            async () =>
            {
                await _templateService.ReorderRowsAsync(id, items);
                return Result.Ok();
            });

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok(new { Message = "Successfully updated" });
    }
}
