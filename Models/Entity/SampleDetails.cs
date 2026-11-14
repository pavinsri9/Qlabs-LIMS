using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Qlabs.Models.Entity;

namespace Testing_Module.Models.Entity
{
    public class SampleDetails : BaseEntity
    {
        public int Id { get; set; }

        public int TestReportId { get; set; }
        public virtual TestReport? TestReport { get; set; }

        public int SampleFieldId { get; set; }
        public virtual SampleFieldMaster? SampleField { get; set; }

        [MaxLength(2000)]
        public string? Value { get; set; }

        public int DisplayOrder { get; set; } = 0;
    }
}

