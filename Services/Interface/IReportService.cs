using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;

namespace Testing_Module.Services.Interface
{
    public interface IReportService
    {
        Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeAsync(string barCode);
        Task<Result<TestReportDetailResponseDto>> SaveOrSubmitReportAsync(CreateOrUpdateTestReportRequestDto dto, int userBioId);
        Task<Result<TestReportDetailResponseDto>> GetReportByIdAsync(int id);
        Task<Result<TestReportDetailResponseDto>> UpdateReportStatusAsync(int id, UpdateTestReportStatusDto dto, int userBioId);
        Task<Result<List<ReportSummaryDto>>> GetReportsAsync(int? status = null, int? labLocation = null);
        Task<Result> DeleteReportAsync(int id, int userBioId);
    }
}
