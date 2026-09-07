using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;

namespace Testing_Module.Models.Entity;

public class ReportTemplate : BaseEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? Note { get; set; }

    public int Version { get; set; } = 1;

    public bool IsActive { get; set; } = true;

    public List<TemplateColumn> Columns { get; set; } = new();

    public List<TemplateRow> Rows { get; set; } = new();
}
