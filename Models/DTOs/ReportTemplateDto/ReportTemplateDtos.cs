using System.ComponentModel.DataAnnotations;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.DTOs.ReportTemplateDto;

public record CreateTemplateColumnDto(
    [Required] string Name,
    ColumnDataType DataType = ColumnDataType.Text,
    int Sequence = 0
);

public record UpdateTemplateColumnDto(
    [Required] string Name,
    ColumnDataType DataType,
    int Sequence,
    bool IsActive = true
);

public record TemplateColumnDto(
    int Id,
    string Name,
    string DataType,
    int Sequence,
    bool IsActive
);

public record CreateTemplateRowDto(
    [Required] string Name,
    int Sequence = 0
);

public record UpdateTemplateRowDto(
    [Required] string Name,
    int Sequence,
    bool IsActive = true
);

public record TemplateRowDto(
    int Id,
    string Name,
    int Sequence,
    bool IsActive
);

public record CreateTemplateDto(
    [Required] [MaxLength(200)] string Name,
    string? Description,
    string? Note = null,
    List<CreateTemplateColumnDto>? Columns = null,
    List<CreateTemplateRowDto>? Rows = null
);

public record UpdateTemplateDto(
    [Required] [MaxLength(200)] string Name,
    string? Description,
    string? Note = null,
    bool IsActive = true
);

public record ReorderItemDto(
    int Id,
    int Sequence
);

public record ReportTemplateDetailDto(
    int Id,
    string Name,
    string? Description,
    string? Note,
    int Version,
    bool IsActive,
    DateTime? CreatedDate,
    DateTime? UpdateDate,
    List<TemplateColumnDto> Columns,
    List<TemplateRowDto> Rows
);

public record ReportTemplateSummaryDto(
    int Id,
    string Name,
    string? Description,
    string? Note,
    int Version,
    bool IsActive,
    DateTime? CreatedDate,
    DateTime? UpdateDate
);
