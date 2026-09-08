using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Qlabs.Models.Entity;

namespace Testing_Module.Models.Entity
{
    public class TestReportSection : BaseEntity
    {
        public int Id { get; set; }

        public int TestReportId { get; set; }
        public virtual TestReport Report { get; set; } = default!;

        public int TestId { get; set; }
        public virtual Test? Test { get; set; }

        public int? TemplateId { get; set; }
        public virtual ReportTemplate? Template { get; set; }

        public int? TestMethodId { get; set; }
        public virtual Qlabs.Models.Entity.TestMethod? TestMethod { get; set; }

        public int TemplateVersionUsed { get; set; }

        [Required]
        [MaxLength(200)]
        public string TestName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Remarks { get; set; }

        public int DisplayOrder { get; set; }

        public virtual ICollection<ReportColumn> Columns { get; set; } = new List<ReportColumn>();
        public virtual ICollection<ReportRow> Rows { get; set; } = new List<ReportRow>();
        public virtual ICollection<ReportCell> Cells { get; set; } = new List<ReportCell>();
    }
}
