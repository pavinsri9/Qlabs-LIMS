using Qlabs.Models.Common;

namespace Testing_Module.Models.Entity
{
    public class ReportCell : BaseEntity
    {
        public int Id { get; set; }

        public int TestReportSectionId { get; set; }

        public virtual TestReportSection Section { get; set; } = default!;

        public int ReportRowId { get; set; }

        public virtual ReportRow Row { get; set; } = default!;

        public int ReportColumnId { get; set; }

        public virtual ReportColumn Column { get; set; } = default!;

        public string? Value { get; set; }
    }
}
