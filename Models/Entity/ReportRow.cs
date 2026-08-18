using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.Entity
{
    public class ReportRow : BaseEntity
    {
        public int Id { get; set; }

        public int TestReportSectionId { get; set; }

        public virtual TestReportSection Section { get; set; } = default!;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = default!;

        public int Sequence { get; set; }

        public FieldType FieldType { get; set; }

        public int? SourceTemplateRowId { get; set; }
    }
}
