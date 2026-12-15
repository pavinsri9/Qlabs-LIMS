using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;

namespace Testing_Module.Services.Interface
{
    public interface IReportService
    {
        Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeAsync(string barCode);
        Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeOrRequestIdAsync(string? barCode, int? testRequestId, int? reportId = null, bool includeExternal = true);
        Task<Result<ReportExternalDetailsDto>> GetReportExternalDetailsAsync(string? barCode, int? testRequestId, int? reportId = null);
        Task<Result<TestReportDetailResponseDto>> SaveOrSubmitReportAsync(CreateOrUpdateTestReportRequestDto dto, int userBioId);
        Task<Result<TestReportDetailResponseDto>> GetReportByIdAsync(int id, bool includeExternal = true);
        Task<Result<TestReportDetailResponseDto>> CheckReportAsync(int id, CheckTestReportDto? dto, int userBioId);
        Task<Result<TestReportDetailResponseDto>> ApproveReportAsync(int id, ApproveTestReportDto? dto, int userBioId);
        Task<Result<TestReportDetailResponseDto>> UpdateReportStatusAsync(int id, UpdateTestReportStatusDto dto, int userBioId);
        Task<Result<TestReportDetailResponseDto>> RejectReportAsync(int id, RejectTestReportDto? dto, int userBioId);
        Task<Result<List<ReportSummaryDto>>> GetReportsAsync(int? status = null, int? labLocationId = null);
        Task<Result> DeleteReportAsync(int id, int userBioId);

        // Dedicated Print Endpoints (TEST_RESULT:PRINT)
        Task<Result<TestReportDetailResponseDto>> GetReportForPrintAsync(int id);
        Task<Result<TestReportDetailResponseDto>> GetReportForPrintByBarcodeOrRequestIdAsync(string? barCode, int? testRequestId);

        // Secondary Columns Management
        Task<Result<ReportColumnDto>> AddSecondaryColumnAsync(int reportId, int sectionId, AddSecondaryColumnDto dto, int userBioId);
        Task<Result<ReportColumnDto>> UpdateReportColumnAsync(int reportId, int sectionId, int columnId, UpdateReportColumnDto dto, int userBioId);
        Task<Result> DeleteReportColumnAsync(int reportId, int sectionId, int columnId, int userBioId);

        // Secondary Rows Management
        Task<Result<ReportRowDto>> AddSecondaryRowAsync(int reportId, int sectionId, AddSecondaryRowDto dto, int userBioId);
        Task<Result<ReportRowDto>> UpdateReportRowAsync(int reportId, int sectionId, int rowId, UpdateReportRowDto dto, int userBioId);
        Task<Result> DeleteReportRowAsync(int reportId, int sectionId, int rowId, int userBioId);
    }
}
