using Microsoft.AspNetCore.Mvc;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Enums;
using Testing_Module.Services.Interface;

namespace Testing_Module.Controllers;

[ApiController]
[Route("api/test-reports")]
public class TestReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public TestReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpPost]
    public async Task<ActionResult<ReportDetailDto>> CreateReport([FromBody] CreateReportRequestDto dto)
    {
        var report = await _reportService.CreateReportAsync(dto);
        return CreatedAtAction(nameof(GetReportById), new { id = report.ReportId }, report);
    }

    [HttpGet]
    public async Task<ActionResult<List<ReportSummaryDto>>> GetReports([FromQuery] int? templateId, [FromQuery] ReportStatus? status)
    {
        var reports = await _reportService.GetReportsAsync(templateId, status);
        return Ok(reports);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReportDetailDto>> GetReportById(int id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        return Ok(report);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReportDetailDto>> UpdateReportMetadata(int id, [FromBody] UpdateReportMetadataDto dto)
    {
        var report = await _reportService.UpdateReportMetadataAsync(id, dto);
        return Ok(report);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        await _reportService.DeleteReportAsync(id);
        return NoContent();
    }

    // Secondary Columns
    [HttpPost("{id:int}/columns")]
    public async Task<ActionResult<ReportColumnDto>> AddSecondaryColumn(int id, [FromBody] AddSecondaryColumnDto dto)
    {
        var column = await _reportService.AddSecondaryColumnAsync(id, dto);
        return Ok(column);
    }

    [HttpPut("{id:int}/columns/{columnId:int}")]
    public async Task<ActionResult<ReportColumnDto>> UpdateReportColumn(int id, int columnId, [FromBody] UpdateReportColumnDto dto)
    {
        var column = await _reportService.UpdateReportColumnAsync(id, columnId, dto);
        return Ok(column);
    }

    [HttpDelete("{id:int}/columns/{columnId:int}")]
    public async Task<IActionResult> DeleteReportColumn(int id, int columnId)
    {
        await _reportService.DeleteReportColumnAsync(id, columnId);
        return NoContent();
    }

    // Secondary Rows
    [HttpPost("{id:int}/rows")]
    public async Task<ActionResult<ReportRowDto>> AddSecondaryRow(int id, [FromBody] AddSecondaryRowDto dto)
    {
        var row = await _reportService.AddSecondaryRowAsync(id, dto);
        return Ok(row);
    }

    [HttpPut("{id:int}/rows/{rowId:int}")]
    public async Task<ActionResult<ReportRowDto>> UpdateReportRow(int id, int rowId, [FromBody] UpdateReportRowDto dto)
    {
        var row = await _reportService.UpdateReportRowAsync(id, rowId, dto);
        return Ok(row);
    }

    [HttpDelete("{id:int}/rows/{rowId:int}")]
    public async Task<IActionResult> DeleteReportRow(int id, int rowId)
    {
        await _reportService.DeleteReportRowAsync(id, rowId);
        return NoContent();
    }

    // Cell Operations
    [HttpPut("{id:int}/cells")]
    public async Task<IActionResult> UpsertBulkCells(int id, [FromBody] BulkCellUpsertDto dto)
    {
        await _reportService.UpsertBulkCellsAsync(id, dto);
        return NoContent();
    }

    [HttpPut("{id:int}/cells/{rowId:int}/{columnId:int}")]
    public async Task<IActionResult> UpsertSingleCell(int id, int rowId, int columnId, [FromBody] SingleCellUpsertDto dto)
    {
        await _reportService.UpsertSingleCellAsync(id, rowId, columnId, dto);
        return NoContent();
    }
}
