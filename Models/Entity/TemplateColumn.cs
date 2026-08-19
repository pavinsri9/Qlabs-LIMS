using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.Entity;

public class TemplateColumn : BaseEntity
{
    public int Id { get; set; }

    public int TemplateId { get; set; }

    public ReportTemplate Template { get; set; } = default!;

    // [Required]
    // [MaxLength(200)]
    public string Name { get; set; } = default!;

    public ColumnDataType DataType { get; set; } = ColumnDataType.Text;

    public int Sequence { get; set; }

    public bool IsActive { get; set; } = true;
}
