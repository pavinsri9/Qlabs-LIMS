using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Enums;

namespace Testing_Module.Services.Interface;

public interface IReportService
{
    Task<ReportDetailDto> CreateReportAsync(CreateReportRequestDto dto);
    Task<List<ReportSummaryDto>> GetReportsAsync(int? templateId = null, ReportStatus? status = null);
    Task<ReportDetailDto> GetReportByIdAsync(int reportId);
    Task<ReportDetailDto> UpdateReportMetadataAsync(int reportId, UpdateReportMetadataDto dto);
    Task DeleteReportAsync(int reportId);

    Task<ReportColumnDto> AddSecondaryColumnAsync(int reportId, AddSecondaryColumnDto dto);
    Task<ReportColumnDto> UpdateReportColumnAsync(int reportId, int columnId, UpdateReportColumnDto dto);
    Task DeleteReportColumnAsync(int reportId, int columnId);

    Task<ReportRowDto> AddSecondaryRowAsync(int reportId, AddSecondaryRowDto dto);
    Task<ReportRowDto> UpdateReportRowAsync(int reportId, int rowId, UpdateReportRowDto dto);
    Task DeleteReportRowAsync(int reportId, int rowId);

    Task UpsertBulkCellsAsync(int reportId, BulkCellUpsertDto dto);
    Task UpsertSingleCellAsync(int reportId, int rowId, int columnId, SingleCellUpsertDto dto);
}
