using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;

namespace Testing_Module.Models.Entity
{
    public class TestReport : BaseEntity
    {
        public int Id { get; set; }

        public int TestRequestId { get; set; }
        public virtual TestRequest? TestRequest { get; set; }

        [Required]
        [MaxLength(100)]
        public string BarCode { get; set; } = string.Empty;
        
        public int? LabLocationId { get; set; }
        public virtual Qlabs.Models.Entity.LabLocation? LabLocation { get; set; }

        public int? TestMethodId { get; set; }
        public virtual Qlabs.Models.Entity.TestMethod? TestMethod { get; set; }

        public TestReportStatus Status { get; set; } = TestReportStatus.Draft;

        public int? CheckedBy { get; set; }
        public DateTime? CheckedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string? Remarks { get; set; }
        
        // --- Revision Lineage ---
        public bool IsRevision { get; set; } = false;
        public int? OriginalReportId { get; set; }
        public virtual TestReport? OriginalReport { get; set; }
        public string? RevisionSuffix { get; set; } = "A";

        public virtual ICollection<TestReportSection> Sections { get; set; } = new List<TestReportSection>();
        public virtual ICollection<SampleDetails> SampleDetails { get; set; } = new List<SampleDetails>();
    }
}
