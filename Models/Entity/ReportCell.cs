using Qlabs.Models.Common;

namespace Testing_Module.Models.Entity;

public class ReportCell : BaseEntity
{
    public int Id { get; set; }

    public int ReportId { get; set; }

    public int ReportRowId { get; set; }

    public ReportRow Row { get; set; } = default!;

    public int ReportColumnId { get; set; }

    public ReportColumn Column { get; set; } = default!;

    public string? Value { get; set; }
}
