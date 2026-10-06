using Qlabs.Models.Common;
using Testing_Module.Models.Entity;

namespace Qlabs.Models.Entity
{
    public class Test : BaseEntity
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Optional mapping to a ReportTemplate.
        /// Multiple Tests can share the same template.
        /// Nullable — a Test may exist without a template assignment.
        /// </summary>
        public int? ReportTemplateId { get; set; }
        public virtual ReportTemplate? ReportTemplate { get; set; }
    }
}
