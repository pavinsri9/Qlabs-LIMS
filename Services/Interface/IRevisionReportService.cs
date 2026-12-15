using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;

namespace Testing_Module.Services.Interface
{
    public interface IRevisionReportService
    {
        Task<Result<List<ReportSummaryDto>>> GetRevisionsAsync(int? status = null, int? labLocationId = null);
        Task<Result<List<EligibleOriginalReportDto>>> GetEligibleOriginalReportsAsync();
        Task<Result<TestReportDetailResponseDto>> CreateRevisionFromOriginalAsync(int originalReportId, int createdBioId);
        Task<Result<TestReportDetailResponseDto>> GetRevisionByIdAsync(int id, bool includeExternal = true);
        Task<Result<RevisionComparisonDto>> GetRevisionComparisonAsync(int revisionReportId);
        Task<Result<TestReportDetailResponseDto>> UpdateRevisionReportAsync(int revisionReportId, CreateOrUpdateTestReportRequestDto dto, int updatedBioId);
        Task<Result<TestReportDetailResponseDto>> CheckRevisionAsync(int revisionReportId, CheckTestReportDto? dto, int checkedBioId);
        Task<Result<TestReportDetailResponseDto>> ApproveRevisionAsync(int revisionReportId, ApproveTestReportDto? dto, int approvedBioId);
        Task<Result<TestReportDetailResponseDto>> RejectRevisionAsync(int revisionReportId, RejectTestReportDto? dto, int rejectedBioId);
        Task<Result> DeleteRevisionAsync(int revisionReportId, int userBioId);
    }
}
