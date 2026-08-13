using System.ComponentModel.DataAnnotations;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.DTOs.TestReportDto;

public record CreateReportRequestDto(
    int TemplateId,
    [Required] [MaxLength(200)] string Name,
    int CreatedBy = 0
);

public record UpdateReportMetadataDto(
    [Required] [MaxLength(200)] string Name,
    ReportStatus Status
);

public record AddSecondaryColumnDto(
    [Required] string Name,
    ColumnDataType DataType = ColumnDataType.Text
);

public record UpdateReportColumnDto(
    [Required] string Name,
    ColumnDataType DataType,
    int Sequence
);

public record AddSecondaryRowDto(
    [Required] string Name
);

public record UpdateReportRowDto(
    [Required] string Name,
    int Sequence
);

public record BulkCellUpsertItemDto(
    int RowId,
    int ColumnId,
    string? Value
);

public record BulkCellUpsertDto(
    [Required] List<BulkCellUpsertItemDto> Cells
);

public record SingleCellUpsertDto(
    string? Value
);

public record ReportColumnDto(
    int Id,
    string Name,
    string DataType,
    string FieldType,
    int Sequence
);

public record ReportRowDto(
    int Id,
    string Name,
    string FieldType,
    int Sequence
);

public record ReportCellDto(
    int RowId,
    int ColumnId,
    string? Value
);

public record ReportDetailDto(
    int ReportId,
    int? TemplateId,
    int TemplateVersionUsed,
    string Name,
    string Status,
    int CreatedBy,
    DateTime? CreatedDate,
    DateTime? UpdateDate,
    List<ReportColumnDto> Columns,
    List<ReportRowDto> Rows,
    List<ReportCellDto> Cells
);

public record ReportSummaryDto(
    int Id,
    int? TemplateId,
    int TemplateVersionUsed,
    string Name,
    string Status,
    int CreatedBy,
    DateTime? CreatedDate,
    DateTime? UpdateDate
);
