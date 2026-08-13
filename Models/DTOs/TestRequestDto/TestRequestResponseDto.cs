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
        public int SampleTypeId { get; set; }
        public string SampleTypeName { get; set; } = string.Empty;
        public int TestStandardId { get; set; }
        public string TestStandardName { get; set; } = string.Empty;
        public string JobNo { get; set; } = string.Empty;
        public string SelectedColor { get; set; } = string.Empty;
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
        public int ServiceTime { get; set; }
        public DateOnly RequireDate { get; set; }
        public TimeOnly RequireTime { get; set; }
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; }

        // --- Internal API Fields (Merged on Get APIs, NOT stored in DB) ---
        public string? StyleNoName { get; set; }
        public string? Buyer { get; set; }
        public string? AgeGroup { get; set; }
        public string? FabricType { get; set; }
        public string? RequiredGsm { get; set; }
        public string? FrabicContent { get; set; }
        public string? PrintCover { get; set; }
        public string? PrintContent { get; set; }
        public List<string> AvailableColors { get; set; } = new List<string>();

        // --- Master Data Relationships ---
        public List<WashCareInstructionResponseDto> WashCares { get; set; } = new List<WashCareInstructionResponseDto>();
        public List<TestResponseDto> Tests { get; set; } = new List<TestResponseDto>();
        public List<CustomerReviewResponseDto> CustomerReviews { get; set; } = new List<CustomerReviewResponseDto>();
    }
}
