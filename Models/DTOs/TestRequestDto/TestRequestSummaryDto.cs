using System;
using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.TestRequestDto
{
    /// <summary>
    /// Lightweight DTO used for the Test Request list view.
    /// All fields are sourced directly from the database — zero internal API calls.
    /// Full detail (FabricDetails, Combos, etc.) is available via GetByIdAsync.
    /// </summary>
    public class TestRequestSummaryDto
    {
        // --- Identity ---
        public int TestRequestId { get; set; }
        public TestRequestStatus Status { get; set; }
        public string BarCode { get; set; } = string.Empty;
        public string TestReportNo { get; set; } = string.Empty;

        // --- Master Data (joined from DB) ---
        public int SampleTypeId { get; set; }
        public string? SampleTypeName { get; set; }

        public int TestStandardId { get; set; }
        public string? TestStandardName { get; set; }

        public int TestStageId { get; set; }
        public string? TestStageName { get; set; }

        public int? LevelId { get; set; }
        public string? LevelName { get; set; }

        // --- Customer Info ---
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

        public string? DivisionHeadName { get; set; }
        public string? DivisionCategory { get; set; }
        public string? ApplicantName
        {
            get => DivisionHeadName;
            set => DivisionHeadName = value;
        }

        public string? ContactPersonName { get; set; }
        public int? ConcernId { get; set; }
        public int? ConcernAddressId { get; set; }
        public string? FmName { get; set; }
        public long? ContactNumber { get; set; }

        // --- Job / Order Info (stored in DB on create) ---
        public int JobId { get; set; }
        public string JobNoId { get; set; } = string.Empty;
        public int FabricId { get; set; }
        public string JobNo { get; set; } = string.Empty;
        public string? EndUse { get; set; }
        public string? Destination { get; set; }
        public int? PrintTypeId { get; set; }
        public string? PrintTypeName { get; set; }
        public int? ColorClassificationId { get; set; }
        public string? ColorClassificationName { get; set; }
        public string? SampleColor { get; set; }

        public int? NumberOfWashes { get; set; }
        public string? WashLaunderingTemperature { get; set; }
        public string? FusingTemperature { get; set; }
        public string? FusingDuration { get; set; }
        public string? FusingPressure { get; set; }
        public string? FusingMachineNo { get; set; }

        // --- Service Info ---
        public int ServiceTime { get; set; }
        public DateOnly RequireDate { get; set; }
        public TimeOnly RequireTime { get; set; }
        public bool IsSampleReturn { get; set; }
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; }

        // --- Reference / Lineage ---
        public int? ReferenceTestRequestId { get; set; }
        public string? ReferenceTestReportNo { get; set; }

        // --- Report Status ---
        public bool IsReportApproved { get; set; }
    }
}
