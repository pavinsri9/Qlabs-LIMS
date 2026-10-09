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
        public bool IsSampleReturn { get; set; } = false;
        public int ReceivedUserBioId { get; set; }

        public List<int> WashCareIds { get; set; } = new List<int>();
        public List<int> TestIds { get; set; } = new List<int>();
        public List<int> CustomerReviewIds { get; set; } = new List<int>();
        public List<int> ColorFastnessIds { get; set; } = new List<int>();
    }
}