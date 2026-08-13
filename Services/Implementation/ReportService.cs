using Qlabs.Exceptions;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Entity;
using Testing_Module.Models.Enums;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Interface;

namespace Testing_Module.Services.Implementation;

public class ReportService : IReportService
{
    private readonly ITestReportRepository _reportRepository;
    private readonly IReportTemplateRepository _templateRepository;

    public ReportService(ITestReportRepository reportRepository, IReportTemplateRepository templateRepository)
    {
        _reportRepository = reportRepository;
        _templateRepository = templateRepository;
    }

    public async Task<ReportDetailDto> CreateReportAsync(CreateReportRequestDto dto)
    {
        var template = await _templateRepository.GetByIdWithDetailsAsync(dto.TemplateId)
            ?? throw new NotFoundException($"Template with ID {dto.TemplateId} was not found.");

        var report = new TestReport
        {
            TemplateId = template.Id,
            TemplateVersionUsed = template.Version,
            Name = dto.Name,
            CreatedBy = dto.CreatedBy,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow,
            Status = ReportStatus.Draft
        };

        // Snapshot clone active primary columns from template
        report.Columns = template.Columns
            .Where(c => c.IsActive && !c.IsDelete)
            .OrderBy(c => c.Sequence)
            .Select(c => new ReportColumn
            {
                Name = c.Name,
                DataType = c.DataType,
                Sequence = c.Sequence,
                FieldType = FieldType.Primary,
                SourceTemplateColumnId = c.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

        // Snapshot clone active primary rows from template
        report.Rows = template.Rows
            .Where(r => r.IsActive && !r.IsDelete)
            .OrderBy(r => r.Sequence)
            .Select(r => new ReportRow
            {
                Name = r.Name,
                Sequence = r.Sequence,
                FieldType = FieldType.Primary,
                SourceTemplateRowId = r.Id,
                CreatedDate = DateTime.UtcNow
            }).ToList();

        await _reportRepository.CreateAsync(report);

        return await GetReportByIdAsync(report.Id);
    }

    public async Task<List<ReportSummaryDto>> GetReportsAsync(int? templateId = null, ReportStatus? status = null)
    {
        var reports = await _reportRepository.GetAllAsync(templateId, status);

        return reports.Select(r => new ReportSummaryDto(
            r.Id,
            r.TemplateId,
            r.TemplateVersionUsed,
            r.Name,
            r.Status.ToString(),
            r.CreatedBy,
            r.CreatedDate,
            r.UpdateDate)).ToList();
    }

    public async Task<ReportDetailDto> GetReportByIdAsync(int reportId)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        return new ReportDetailDto(
            report.Id,
            report.TemplateId,
            report.TemplateVersionUsed,
            report.Name,
            report.Status.ToString(),
            report.CreatedBy,
            report.CreatedDate,
            report.UpdateDate,
            report.Columns.Where(c => !c.IsDelete).Select(c => new ReportColumnDto(c.Id, c.Name, c.DataType.ToString(), c.FieldType.ToString(), c.Sequence)).ToList(),
            report.Rows.Where(r => !r.IsDelete).Select(r => new ReportRowDto(r.Id, r.Name, r.FieldType.ToString(), r.Sequence)).ToList(),
            report.Cells.Where(c => !c.IsDelete).Select(c => new ReportCellDto(c.ReportRowId, c.ReportColumnId, c.Value)).ToList()
        );
    }

    public async Task<ReportDetailDto> UpdateReportMetadataAsync(int reportId, UpdateReportMetadataDto dto)
    {
        var report = await _reportRepository.GetByIdAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        report.Name = dto.Name;
        report.Status = dto.Status;
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.UpdateAsync(report);
        return await GetReportByIdAsync(reportId);
    }

    public async Task DeleteReportAsync(int reportId)
    {
        var result = await _reportRepository.DeleteAsync(reportId);
        if (result.IsFailed)
        {
            throw new NotFoundException(result.Errors.First().Message);
        }
    }

    public async Task<ReportColumnDto> AddSecondaryColumnAsync(int reportId, AddSecondaryColumnDto dto)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        if (report.Columns.Any(c => c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && !c.IsDelete))
        {
            throw new ConflictException($"Column with name '{dto.Name}' already exists in report.");
        }

        int maxSeq = report.Columns.Count > 0 ? report.Columns.Max(c => c.Sequence) : 0;

        var column = new ReportColumn
        {
            ReportId = reportId,
            Name = dto.Name,
            DataType = dto.DataType,
            Sequence = maxSeq + 1,
            FieldType = FieldType.Secondary,
            SourceTemplateColumnId = null,
            CreatedDate = DateTime.UtcNow
        };

        report.Columns.Add(column);
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();

        return new ReportColumnDto(column.Id, column.Name, column.DataType.ToString(), column.FieldType.ToString(), column.Sequence);
    }

    public async Task<ReportColumnDto> UpdateReportColumnAsync(int reportId, int columnId, UpdateReportColumnDto dto)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        var column = report.Columns.FirstOrDefault(c => c.Id == columnId && !c.IsDelete)
            ?? throw new NotFoundException($"Column with ID {columnId} was not found in report {reportId}.");

        if (report.Columns.Any(c => c.Id != columnId && c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && !c.IsDelete))
        {
            throw new ConflictException($"Column with name '{dto.Name}' already exists in report.");
        }

        column.Name = dto.Name;
        column.DataType = dto.DataType;
        column.Sequence = dto.Sequence;
        column.UpdateDate = DateTime.UtcNow;
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();

        return new ReportColumnDto(column.Id, column.Name, column.DataType.ToString(), column.FieldType.ToString(), column.Sequence);
    }

    public async Task DeleteReportColumnAsync(int reportId, int columnId)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        var column = report.Columns.FirstOrDefault(c => c.Id == columnId && !c.IsDelete)
            ?? throw new NotFoundException($"Column with ID {columnId} was not found in report {reportId}.");

        if (column.FieldType == FieldType.Primary)
        {
            throw new ConflictException($"Cannot delete primary column '{column.Name}'. Primary columns are cloned from template snapshot and cannot be removed.");
        }

        column.IsDelete = true;
        column.UpdateDate = DateTime.UtcNow;
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();
    }

    public async Task<ReportRowDto> AddSecondaryRowAsync(int reportId, AddSecondaryRowDto dto)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        if (report.Rows.Any(r => r.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && !r.IsDelete))
        {
            throw new ConflictException($"Row with name '{dto.Name}' already exists in report.");
        }

        int maxSeq = report.Rows.Count > 0 ? report.Rows.Max(r => r.Sequence) : 0;

        var row = new ReportRow
        {
            ReportId = reportId,
            Name = dto.Name,
            Sequence = maxSeq + 1,
            FieldType = FieldType.Secondary,
            SourceTemplateRowId = null,
            CreatedDate = DateTime.UtcNow
        };

        report.Rows.Add(row);
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();

        return new ReportRowDto(row.Id, row.Name, row.FieldType.ToString(), row.Sequence);
    }

    public async Task<ReportRowDto> UpdateReportRowAsync(int reportId, int rowId, UpdateReportRowDto dto)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        var row = report.Rows.FirstOrDefault(r => r.Id == rowId && !r.IsDelete)
            ?? throw new NotFoundException($"Row with ID {rowId} was not found in report {reportId}.");

        if (report.Rows.Any(r => r.Id != rowId && r.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && !r.IsDelete))
        {
            throw new ConflictException($"Row with name '{dto.Name}' already exists in report.");
        }

        row.Name = dto.Name;
        row.Sequence = dto.Sequence;
        row.UpdateDate = DateTime.UtcNow;
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();

        return new ReportRowDto(row.Id, row.Name, row.FieldType.ToString(), row.Sequence);
    }

    public async Task DeleteReportRowAsync(int reportId, int rowId)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        var row = report.Rows.FirstOrDefault(r => r.Id == rowId && !r.IsDelete)
            ?? throw new NotFoundException($"Row with ID {rowId} was not found in report {reportId}.");

        if (row.FieldType == FieldType.Primary)
        {
            throw new ConflictException($"Cannot delete primary row '{row.Name}'. Primary rows are cloned from template snapshot and cannot be removed.");
        }

        row.IsDelete = true;
        row.UpdateDate = DateTime.UtcNow;
        report.UpdateDate = DateTime.UtcNow;

        await _reportRepository.SaveChangesAsync();
    }

    public async Task UpsertBulkCellsAsync(int reportId, BulkCellUpsertDto dto)
    {
        var report = await _reportRepository.GetByIdWithDetailsAsync(reportId)
            ?? throw new NotFoundException($"Test report with ID {reportId} was not found.");

        var validRowIds = report.Rows.Where(r => !r.IsDelete).Select(r => r.Id).ToHashSet();
        var columnsMap = report.Columns.Where(c => !c.IsDelete).ToDictionary(c => c.Id);

        foreach (var item in dto.Cells)
        {
            if (!validRowIds.Contains(item.RowId))
            {
                throw new ValidationException($"Row ID {item.RowId} does not belong to report {reportId}.");
            }

            if (!columnsMap.TryGetValue(item.ColumnId, out var column))
            {
                throw new ValidationException($"Column ID {item.ColumnId} does not belong to report {reportId}.");
            }

            ValidateValueForDataType(item.Value, column.DataType, column.Name);

            var cell = report.Cells.FirstOrDefault(c => c.ReportRowId == item.RowId && c.ReportColumnId == item.ColumnId && !c.IsDelete);
            if (cell != null)
            {
                cell.Value = item.Value;
                cell.UpdateDate = DateTime.UtcNow;
            }
            else
            {
                report.Cells.Add(new ReportCell
                {
                    ReportId = reportId,
                    ReportRowId = item.RowId,
                    ReportColumnId = item.ColumnId,
                    Value = item.Value,
                    CreatedDate = DateTime.UtcNow
                });
            }
        }

        report.UpdateDate = DateTime.UtcNow;
        await _reportRepository.SaveChangesAsync();
    }

    public async Task UpsertSingleCellAsync(int reportId, int rowId, int columnId, SingleCellUpsertDto dto)
    {
        await UpsertBulkCellsAsync(reportId, new BulkCellUpsertDto(new List<BulkCellUpsertItemDto>
        {
            new BulkCellUpsertItemDto(rowId, columnId, dto.Value)
        }));
    }

    private static void ValidateValueForDataType(string? value, ColumnDataType dataType, string colName)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        switch (dataType)
        {
            case ColumnDataType.Number:
                if (!double.TryParse(value, out _))
                {
                    throw new ValidationException($"Value '{value}' is invalid for Number column '{colName}'.");
                }
                break;
            case ColumnDataType.Date:
                if (!DateTime.TryParse(value, out _))
                {
                    throw new ValidationException($"Value '{value}' is invalid for Date column '{colName}'.");
                }
                break;
            case ColumnDataType.Boolean:
                if (!bool.TryParse(value, out _) && value != "0" && value != "1")
                {
                    throw new ValidationException($"Value '{value}' is invalid for Boolean column '{colName}'.");
                }
                break;
            case ColumnDataType.Text:
            default:
                break;
        }
    }
}
