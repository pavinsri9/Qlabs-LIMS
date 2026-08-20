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
        public string TestReportNo {get; set;} = string.Empty;

        public LabLocation LabLocation { get; set; } = LabLocation.PanickampalayamPerundurai;

        public TestReportStatus Status { get; set; } = TestReportStatus.Draft;

        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }

        public virtual ICollection<TestReportSection> Sections { get; set; } = new List<TestReportSection>();
    }
}
