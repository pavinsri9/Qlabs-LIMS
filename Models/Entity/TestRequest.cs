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
        public string? ContactPersonName { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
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
        public string? Brand { get; set; }
        public string? EndUse { get; set; }
        public string? Counts { get; set; } = string.Empty;
        public string? Dia { get; set; } = string.Empty;
        public string? Size { get; set; } = string.Empty;
        public string? BuyingOffice { get; set; } = string.Empty;
        public string? Lot { get; set; } = string.Empty;
        public string? Destination { get; set; } = string.Empty;
        public string? Others { get; set; }
        public string? PrintType { get; set; }
        public string? PrintColor { get; set; }
        public string? FusingSpecification { get; set; }
        public int? GarmentCareId { get; set; }   
        public string? GarmentCareValue { get; set; } = string.Empty;
        //Test urgent status//
        public int ServiceTime { get; set; }        
        public DateOnly RequireDate { get; set; } 
        public TimeOnly RequireTime { get; set; } 
        public bool IsSampleReturn { get; set; } = false;
        
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        // --- MASTER DATA RELATIONSHIPS ---
        public virtual ICollection<WashCareInstruction> WashCares { get; set; } = new List<WashCareInstruction>();
        public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
        public virtual ICollection<CustomerReview> CustomerReviews { get; set; } = new List<CustomerReview>();   
        public virtual ICollection<ColorFastness> ColorFastnesses { get; set; } = new List<ColorFastness>();
    }
}