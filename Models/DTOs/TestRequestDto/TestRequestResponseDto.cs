using System;
using System.Collections.Generic;
using Qlabs.Models.DTOs.ColorFastnessDto;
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
        public string? ContactPersonName { get; set; }
        public string? Address { get; set; }
        public string? FmName { get; set; }
        public string? Email { get; set; }
        public long? ContactNumber { get; set; }

        public int JobId { get; set; }
        public string JobNoId { get; set; } = string.Empty;
        public int FabricId { get; set; }
        public string JobNo { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public string? EndUse { get; set; }
        public string? Counts { get; set; }
        public string? Dia { get; set; }
        public string? Size { get; set; }
        public string? BuyingOffice { get; set; }
        public string? Lot { get; set; }
        public string? Destination { get; set; }
        public string? Others { get; set; }
        public string? PrintType { get; set; }
        public string? PrintColor { get; set; }
        public string? FusingSpecification { get; set; }
        public int? GarmentCareId { get; set; }
        public string? GarmentCareValue { get; set; }
        public int ServiceTime { get; set; }
        public DateOnly RequireDate { get; set; }
        public TimeOnly RequireTime { get; set; }
        public bool IsSampleReturn { get; set; }
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; }

        // --- Combined Internal API Responses ---
        public List<FabricDetailsDto> FabricDetails { get; set; } = new List<FabricDetailsDto>();
        public List<ComboDto> Combos { get; set; } = new List<ComboDto>();

        // --- Helper Fields mapped from Internal API ---
        public string? StyleNo { get; set; }
        public string? Buyer { get; set; }
        public string? AgeGroup { get; set; }

        // --- Master Data Relationships ---
        public List<WashCareInstructionResponseDto> WashCares { get; set; } = new List<WashCareInstructionResponseDto>();
        public List<TestResponseDto> Tests { get; set; } = new List<TestResponseDto>();
        public List<CustomerReviewResponseDto> CustomerReviews { get; set; } = new List<CustomerReviewResponseDto>();
        public List<ColorFastnessResponseDto> ColorFastnesses { get; set; } = new List<ColorFastnessResponseDto>();

        // --- Report Status Indicator ---
        public bool IsReportApproved { get; set; }
    }
}