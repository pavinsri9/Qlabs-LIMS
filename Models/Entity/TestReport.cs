using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.Entity;

public class TestReport : BaseEntity
{
    public int Id { get; set; }

    public int? TemplateId { get; set; }

    public ReportTemplate? Template { get; set; }

    public int TemplateVersionUsed { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = default!;

    public ReportStatus Status { get; set; } = ReportStatus.Draft;

    public List<ReportColumn> Columns { get; set; } = new();

    public List<ReportRow> Rows { get; set; } = new();

    public List<ReportCell> Cells { get; set; } = new();
}
