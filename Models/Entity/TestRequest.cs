using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Qlabs.Models.Common;
using Qlabs.Models.Enums;
using Qlabs_Api_main.Models.Entity;

namespace Qlabs.Models.Entity
{
    public class TestRequest : BaseEntity
    {
        public int TestRequestId { get; set; }
        public TestRequestStatus Status { get; set; } = TestRequestStatus.Received;
        
        public int SampleTypeId { get; set; }    
        public virtual SampleType? SampleType { get; set; }

        public int TestStandardId { get; set; }
        public virtual TestStandard? TestStandard { get; set; }

        public int TestStageId { get; set; }
        public virtual TestStage? TestStage { get; set; }

        public int? LevelId { get; set; }
        public virtual Level? Level { get; set; }

        // --- Customer Details ---
        public int ApplicantBioId { get; set; }
        // Backward-compatibility alias
        [NotMapped]
        public int UserBioId
        {
            get => ApplicantBioId;
            set => ApplicantBioId = value;
        }

        public int? DivisionId { get; set; }
        public virtual Division? Division { get; set; }
        public int? ConcernId { get; set; }
        public int? ConcernAddressId { get; set; }
        public string? ContactPersonName { get; set; } = string.Empty;
        public string? FmName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public long? ContactNumber { get; set; }
 
        // --- Information Required On Report ---
        public string BarCode { get; set; } = string.Empty;
        public string TestReportNo { get; set; } = string.Empty;
        public int JobId { get; set; }
        public string JobNoId { get; set; } = string.Empty;
        public int FabricId { get; set; }
        public string JobNo { get; set; } = string.Empty;
        public string? EndUse { get; set; }
        public string? Counts { get; set; } = string.Empty;
        public string? Dia { get; set; } = string.Empty;
        public string? DcNo { get; set; } = string.Empty;
        public string? Size { get; set; } = string.Empty;
        public string? Lot { get; set; } = string.Empty;
        public string? Destination { get; set; } = string.Empty;
        public string? Others { get; set; }
        public int? PrintTypeId { get; set; }
        public virtual PrintType? PrintTypeNav { get; set; }
        public int? ColorClassificationId { get; set; }
        public virtual ColorClassification? ColorClassification { get; set; }
        public string? PrintColor { get; set; }
        public string? SampleColor { get; set; }
        //Test urgent status//
        public int ServiceTime { get; set; }        
        public DateOnly RequireDate { get; set; } 
        public TimeOnly RequireTime { get; set; } 
        public bool IsSampleReturn { get; set; } = false;
        
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        // --- Testing Specifications ---
        public int? NumberOfWashes { get; set; }
        public string? WashLaunderingTemperature { get; set; }

        // --- Fusing Specification ---
        public string? FusingTemperature { get; set; }
        public string? FusingDuration { get; set; }
        public string? FusingPressure { get; set; }
        public string? FusingMachineNo { get; set; }

        // --- Lineage / Clone Tracking ---
        public int? ReferenceTestRequestId { get; set; }
        public virtual TestRequest? ReferenceTestRequest { get; set; }

        // --- MASTER DATA RELATIONSHIPS ---
        public virtual ICollection<WashCareInstruction> WashCares { get; set; } = new List<WashCareInstruction>();
        public virtual ICollection<TestRequestWashCareImage> WashCareImages { get; set; } = new List<TestRequestWashCareImage>();
        public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
        public virtual ICollection<CustomerReview> CustomerReviews { get; set; } = new List<CustomerReview>();
    }
}