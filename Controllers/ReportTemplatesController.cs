using Microsoft.AspNetCore.Mvc;
using Testing_Module.Models.DTOs.ReportTemplateDto;
using Testing_Module.Services.Interface;

namespace Testing_Module.Controllers;

[ApiController]
[Route("api/report-templates")]
public class ReportTemplatesController : ControllerBase
{
    private readonly ITemplateService _templateService;

    public ReportTemplatesController(ITemplateService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReportTemplateSummaryDto>>> GetTemplates([FromQuery] bool? isActive)
    {
        var templates = await _templateService.GetTemplatesAsync(isActive);
        return Ok(templates);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReportTemplateDetailDto>> GetTemplateById(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        return Ok(template);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTemplateDto dto)
    {
        var template = await _templateService.CreateTemplateAsync(dto);
        return Ok(new { Message = "Successfully saved" });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTemplate(int id, [FromBody] UpdateTemplateDto dto)
    {
        var template = await _templateService.UpdateTemplateAsync(id, dto);
        return Ok(new { Message = "Successfully updated" });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> SoftDeleteTemplate(int id)
    {
        await _templateService.SoftDeleteTemplateAsync(id);
        return NoContent();
    }

    // Column Management
    [HttpPost("{id:int}/columns")]
    public async Task<IActionResult> AddColumn(int id, [FromBody] CreateTemplateColumnDto dto)
    {
        var col = await _templateService.AddColumnAsync(id, dto);
        return Ok(new { Message = "Successfully saved" });
    }

    [HttpPut("{id:int}/columns/{columnId:int}")]
    public async Task<IActionResult> UpdateColumn(int id, int columnId, [FromBody] UpdateTemplateColumnDto dto)
    {
        var col = await _templateService.UpdateColumnAsync(id, columnId, dto);
        return Ok(new { Message = "Successfully updated" });
    }

    [HttpDelete("{id:int}/columns/{columnId:int}")]
    public async Task<IActionResult> DeleteColumn(int id, int columnId)
    {
        await _templateService.DeleteColumnAsync(id, columnId);
        return NoContent();
    }

    [HttpPut("{id:int}/columns/reorder")]
    public async Task<IActionResult> ReorderColumns(int id, [FromBody] List<ReorderItemDto> items)
    {
        await _templateService.ReorderColumnsAsync(id, items);
        return Ok(new { Message = "Successfully updated" });
    }

    // Row Management
    [HttpPost("{id:int}/rows")]
    public async Task<IActionResult> AddRow(int id, [FromBody] CreateTemplateRowDto dto)
    {
        var row = await _templateService.AddRowAsync(id, dto);
        return Ok(new { Message = "Successfully saved" });
    }

    [HttpPut("{id:int}/rows/{rowId:int}")]
    public async Task<IActionResult> UpdateRow(int id, int rowId, [FromBody] UpdateTemplateRowDto dto)
    {
        var row = await _templateService.UpdateRowAsync(id, rowId, dto);
        return Ok(new { Message = "Successfully updated" });
    }

    [HttpDelete("{id:int}/rows/{rowId:int}")]
    public async Task<IActionResult> DeleteRow(int id, int rowId)
    {
        await _templateService.DeleteRowAsync(id, rowId);
        return NoContent();
    }

    [HttpPut("{id:int}/rows/reorder")]
    public async Task<IActionResult> ReorderRows(int id, [FromBody] List<ReorderItemDto> items)
    {
        await _templateService.ReorderRowsAsync(id, items);
        return Ok(new { Message = "Successfully updated" });
    }
}
