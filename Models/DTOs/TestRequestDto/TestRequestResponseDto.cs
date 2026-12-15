using System;
using System.Collections.Generic;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.DTOs.WashCareInstructionDto;
using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.TestRequestDto
{
    public class TestRequestResponseDto
    {
        // --- Database Fields ---
        public int TestRequestId { get; set; }
        public TestRequestStatus Status { get; set; }
        public string BarCode { get; set; } = string.Empty;
        public string TestReportNo { get; set; } = string.Empty;
        public int SampleTypeId { get; set; }
        public string SampleTypeName { get; set; } = string.Empty;
        public int TestStandardId { get; set; }
        public string TestStandardName { get; set; } = string.Empty;
        public int TestStageId { get; set; }
        public string? TestStageName { get; set; }
        public int? LevelId { get; set; }
        public string? LevelName { get; set; } = string.Empty;

        // --- Customer Details ---
        public int ApplicantBioId { get; set; }
        public int UserBioId
        {
            get => ApplicantBioId;
            set => ApplicantBioId = value;
        }

        public string? ApplicantName { get; set; }

        public int? DivisionId { get; set; }
        public int? ApplicantId
        {
            get => DivisionId;
            set => DivisionId = value;
        }

        public string? DivisionHeadName { get; set; }
        public string? DivisionCategory { get; set; }
        public int? ConcernId { get; set; }
        public string? FacilityName { get; set; }
        public int? ConcernAddressId { get; set; }
        public string? FacilityAddress { get; set; }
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
        public int? PrintTypeId { get; set; }
        public string? PrintTypeName { get; set; }   // resolved from nav property
        public int? ColorClassificationId { get; set; }
        public string? ColorClassificationName { get; set; } // resolved from nav property
        public string? PrintColor { get; set; }
        public string? SampleColor { get; set; }        // new — from combos API
        public int ServiceTime { get; set; }
        public DateOnly RequireDate { get; set; }
        public TimeOnly RequireTime { get; set; }
        public bool IsSampleReturn { get; set; }
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; }

        public int? NumberOfWashes { get; set; }
        public string? WashLaunderingTemperature { get; set; }
        public string? FusingTemperature { get; set; }
        public string? FusingDuration { get; set; }
        public string? FusingPressure { get; set; }
        public string? FusingMachineNo { get; set; }

        // --- Combined Internal API Responses ---
        public List<FabricDetailsDto> FabricDetails { get; set; } = new List<FabricDetailsDto>();
        public List<ComboDto> Combos { get; set; } = new List<ComboDto>();

        // --- Helper Fields mapped from Internal API ---
        public string? StyleNo { get; set; }
        public string? Buyer { get; set; }
        public string? AgeGroup { get; set; }
        public string? OrderNo { get; set; }

        // --- Master Data Relationships ---
        public List<WashCareInstructionResponseDto> WashCares { get; set; } = new List<WashCareInstructionResponseDto>();
        public List<TestRequestWashCareImageDto> WashCareImages { get; set; } = new List<TestRequestWashCareImageDto>();
        public List<TestResponseDto> Tests { get; set; } = new List<TestResponseDto>();
        public List<CustomerReviewResponseDto> CustomerReviews { get; set; } = new List<CustomerReviewResponseDto>();

        // --- Lineage / Clone Tracking ---
        public int? ReferenceTestRequestId { get; set; }
        public string? ReferenceTestReportNo { get; set; }

        // --- Report Status Indicator ---
        public bool IsReportApproved { get; set; }
    }
}