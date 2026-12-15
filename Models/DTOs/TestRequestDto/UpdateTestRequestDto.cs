using System;
using System.Collections.Generic;
using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.TestRequestDto
{
    public class UpdateTestRequestDto
    {
        public TestRequestStatus Status { get; set; }
        public int SampleTypeId { get; set; }
        public int TestStandardId { get; set; }
        public int TestStageId { get; set; }
        public int? LevelId { get; set; }
        public string? BarCode { get; set; }

        // --- Customer Details ---
        public int ApplicantBioId { get; set; }
        public int UserBioId
        {
            get => ApplicantBioId;
            set => ApplicantBioId = value;
        }

        public int? DivisionId { get; set; }
        public int? ApplicantId
        {
            get => DivisionId;
            set => DivisionId = value;
        }
        public int? ConcernId { get; set; }
        public int? ConcernAddressId { get; set; }
        public string? ContactPersonName { get; set; }
        public string? FmName { get; set; }
        public string? Email { get; set; }
        public long? ContactNumber { get; set; }

        public int JobId { get; set; }
        public string JobNoId { get; set; } = string.Empty;
        public int FabricId { get; set; }
        public string JobNo { get; set; } = string.Empty;
        public string? EndUse { get; set; }
        public string? Counts { get; set; }
        public string? Dia { get; set; }
        public string? DcNo { get; set; }
        public string? Size { get; set; }
        public string? Lot { get; set; }
        public string? Destination { get; set; }
        public string? Others { get; set; }
        public int? PrintTypeId { get; set; }       // nullable FK to PrintType master
        public int? ColorClassificationId { get; set; } // nullable FK to ColorClassification master
        public string? PrintColor { get; set; }
        public string? SampleColor { get; set; }        // new — stored from combos API selection
        public int ServiceTime { get; set; }
        public DateOnly RequireDate { get; set; }
        public TimeOnly RequireTime { get; set; }
        public bool IsSampleReturn { get; set; } = false;
        public int ReceivedUserBioId { get; set; }

        public int? NumberOfWashes { get; set; }
        public string? WashLaunderingTemperature { get; set; }
        public string? FusingTemperature { get; set; }
        public string? FusingDuration { get; set; }
        public string? FusingPressure { get; set; }
        public string? FusingMachineNo { get; set; }

        public List<int> WashCareIds { get; set; } = new List<int>();
        public List<string> WashCareImageFileNames { get; set; } = new List<string>();
        public List<int> TestIds { get; set; } = new List<int>();
        public List<int> CustomerReviewIds { get; set; } = new List<int>();

        // Lineage / Reference tracking
        public int? ReferenceTestRequestId { get; set; }
    }
}