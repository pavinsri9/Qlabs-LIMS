using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Qlabs.Models.DTOs;
using Qlabs.Models.Enums;
using Testing_Module.Models.Enums;

namespace Testing_Module.Models.DTOs.TestReportDto
{
    // --- POST / PUT Request DTOs ---
    public record CreateOrUpdateTestReportRequestDto(
        [Required] string BarCode,
        string? TestReportNo = null,
        int? LabLocationId = null,
        int? TestMethodId = null,
        TestReportStatus Status = TestReportStatus.Draft, // 0 = Draft, 1 = Pending
        string? Remarks = null,
        List<SaveTestReportSectionDto>? Sections = null,
        int? ReportId = null,
        bool? IsRevision = null
    );

    public record SaveTestReportSectionDto(
        int TestId,
        int? TemplateId,
        List<BulkCellUpsertItemDto> Cells,
        string? Remarks = null,
        int? TestMethodId = null,
        string? Description = null
    );

    public record UpdateTestReportStatusDto(
        TestReportStatus Status, // 1 = PendingChecking, 2 = Approved, 3 = Reject, 4 = PendingApproval
        string? Remarks = null
    );

    public record CheckTestReportDto(
        string? Remarks = null
    );

    public record ApproveTestReportDto(
        string? Remarks = null
    );

    public record RejectTestReportDto(
        string? Remarks = null
    );

    public record AddSecondaryColumnDto(
        [Required] string Name,
        ColumnDataType DataType = ColumnDataType.Text
    );

    public record UpdateReportColumnDto(
        [Required] string Name,
        ColumnDataType DataType,
        int Sequence
    );

    public record AddSecondaryRowDto(
        [Required] string Name
    );

    public record UpdateReportRowDto(
        [Required] string Name,
        int Sequence
    );

    public record BulkCellUpsertItemDto(
        int RowId,
        int ColumnId,
        string? Value
    );

    public record BulkCellUpsertDto(
        [Required] List<BulkCellUpsertItemDto> Cells
    );

    public record SingleCellUpsertDto(
        string? Value
    );

    // --- Detail / Grid Models ---
    public record ReportColumnDto(
        int Id,
        string Name,
        string DataType,
        string FieldType,
        int Sequence
    );

    public record ReportRowDto(
        int Id,
        string Name,
        string FieldType,
        int Sequence
    );

    public record ReportCellDto(
        int RowId,
        int ColumnId,
        string? Value
    );

    public record ReportSectionDetailDto(
        int? SectionId,
        int TestId,
        string TestName,
        int? TemplateId,
        string? Description,
        List<ReportColumnDto> Columns,
        List<ReportRowDto> Rows,
        List<ReportCellDto> Cells,
        string? Remarks = null,
        int? TestMethodId = null,
        string? TestMethodName = null,
        string? TestMethodDescription = null
    );

    public record LabLocationDto(
        int? LabLocationId,
        string? LabName,
        string? ShortCode = null,
        int? ConcernId = null,
        string? ConcernName = null,
        int? ConcernAddressId = null,
        string? ConcernAddress = null,
        string? Email = null,
        string? Phone = null,
        string? Mobile = null,
        string? Fax = null
    );

    public record TestMethodSummaryDto(
        int? TestMethodId,
        string? TestMethodName,
        int? TestStandardId = null,
        string? TestStandardName = null,
        string? Description = null
    );

    public record ReportCustomerDetailsDto(
        string? DivisionHeadName,
        string? ContactPersonName,
        string? ApplicantName = null
    )
    {
        public string? ApplicantName { get; init; } = ApplicantName ?? DivisionHeadName;
    };

    public record ReportWashCareDto(
        int GroupId,
        int WashCareInstructionId,
        string? WashCareInstructionName
    );

    public record ReportWashCareImageDto(
        string ImageFileName,
        string? WashCareGroup = null,
        string? Instruction = null
    );

    public record ReportExternalDetailsDto(
        int TestRequestId,
        int? ReportId,
        string? StyleNo,
        string? Buyer,
        string? AgeGroup,
        List<ComboDto> Combos,
        string? Gsm,
        string? IsType,
        string? FabricFullName,
        string? Yarn,
        string? Ratio,
        string? OrderNo,
        List<ReportWashCareImageDto>? WashCareImages,
        string? ConcernName,
        string? ConcernAddress,
        string? CreatedBy,
        string? CheckedBy,
        string? ApprovedBy,
        string? RejectedBy
    );

    public record ReportSampleDetailsDto(
        string? JobNo,
        string? StyleNo,
        string? Buyer,
        string? AgeGroup,
        List<ComboDto> Combos,
        string? Gsm,
        string? IsType,
        string? FabricFullName,
        string? Yarn,
        string? Ratio,
        string? PrintType,
        List<ReportWashCareDto> WashCare,
        string? SampleTypeName = null,
        string? OrderNo = null,
        string? SampleColor = null,
        string? SampleDescription = null,
        string? DcNo = null,
        string? Dia = null,
        string? Lot = null,
        List<ReportWashCareImageDto>? WashCareImages = null
    );

    public record ReportTestInfoDto(
        string? TestStandardName,
        string? TestStageName,
        int? NumberOfWashes,
        string? WashLaunderingTemperature,
        string? FusingTemperature,
        string? FusingDuration,
        string? FusingPressure,
        string? FusingMachineNo
    );

    public record ReportTestSummaryDto(
        DateTime ReceivedDate,
        DateTime? ApprovedDate,
        string TestPeriod,
        string? TestStage
    );

    // --- Dynamic Sample Details DTOs ---
    public record SampleDetailItemDto(
        int? Id,
        int SampleFieldId,
        string FieldName,
        int FieldType,
        string? ApiFieldKey,
        string? Value,
        int DisplayOrder,
        bool IsEditable = true
    );

    public record SaveSampleDetailItemDto(
        int? Id,
        [Required] int SampleFieldId,
        string? Value,
        int DisplayOrder
    );

    public record BulkSaveSampleDetailsRequestDto(
        [Required] List<SaveSampleDetailItemDto> Items
    );

    // --- Main GET Response DTO ---
    public record TestReportDetailResponseDto(
        int? ReportId,
        int TestRequestId,
        string BarCode,
        string? TestReportNo,
        TestReportStatus Status,
        string StatusText,
        LabLocationDto? LabLocation,
        TestMethodSummaryDto? TestMethod,
        ReportCustomerDetailsDto CustomerDetails,
        ReportSampleDetailsDto SampleDetails,
        ReportTestSummaryDto TestSummary,
        string? CreatedBy,
        string? CheckedBy,
        DateTime? CheckedDate,
        string? ApprovedBy,
        DateTime? ApprovedDate,
        string? RejectedBy,
        DateTime? RejectedDate,
        List<ReportSectionDetailDto> TestSections,
        int? ServiceTime = null,
        string? Priority = null,
        ReportTestInfoDto? TestInfo = null,
        bool IsRevision = false,
        int? OriginalReportId = null,
        string? OriginalReportNo = null,
        string? RevisionSuffix = null,
        List<SampleDetailItemDto>? DynamicSampleDetails = null
    );

    // --- Summary for List Endpoints ---
    public record ReportSummaryDto(
        int Id,
        int TestRequestId,
        string BarCode,
        string? TestReportNo,
        TestReportStatus Status,
        string StatusText,
        int? LabLocationId,
        string? LabLocationName,
        int? TestMethodId,
        string? TestMethodName,
        string? ApplicantName,
        string? JobNo,
        string? CreatedBy,
        string? CheckedBy,
        DateTime? CheckedDate,
        string? ApprovedBy,
        DateTime? ApprovedDate,
        string? RejectedBy,
        DateTime? RejectedDate,
        DateTime? CreatedDate,
        DateTime? UpdateDate,
        int? ServiceTime = null,
        string? Priority = null,
        string? BuyerName = null,
        bool IsRevision = false,
        int? OriginalReportId = null,
        string? OriginalReportNo = null,
        string? RevisionSuffix = null
    );

    // --- Revision DTOs ---
    public record EligibleOriginalReportDto(
        int ReportId,
        int TestRequestId,
        string BarCode,
        string TestReportNo,
        string? JobNo,
        string? Buyer,
        string? StyleNo,
        DateTime? ApprovedDate
    );

    public record CreateRevisionDto(
        int OriginalReportId,
        string? Remarks = null
    );

    public record CellDifferenceDto(
        int TestId,
        string TestName,
        int RowId,
        string RowName,
        int ColumnId,
        string ColumnName,
        string? OriginalValue,
        string? RevisedValue,
        bool ConclusionChanged
    );

    public record RevisionComparisonDto(
        TestReportDetailResponseDto OriginalReport,
        TestReportDetailResponseDto RevisionReport,
        List<CellDifferenceDto> Differences
    );
}
