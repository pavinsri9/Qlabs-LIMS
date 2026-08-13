using Testing_Module.Models.DTOs.ReportTemplateDto;

namespace Testing_Module.Services.Interface;

public interface ITemplateService
{
    Task<List<ReportTemplateSummaryDto>> GetTemplatesAsync(bool? isActive = null);
    Task<ReportTemplateDetailDto> GetTemplateByIdAsync(int id);
    Task<ReportTemplateDetailDto> CreateTemplateAsync(CreateTemplateDto dto);
    Task<ReportTemplateDetailDto> UpdateTemplateAsync(int id, UpdateTemplateDto dto);
    Task SoftDeleteTemplateAsync(int id);

    Task<TemplateColumnDto> AddColumnAsync(int templateId, CreateTemplateColumnDto dto);
    Task<TemplateColumnDto> UpdateColumnAsync(int templateId, int columnId, UpdateTemplateColumnDto dto);
    Task DeleteColumnAsync(int templateId, int columnId);
    Task ReorderColumnsAsync(int templateId, List<ReorderItemDto> items);

    Task<TemplateRowDto> AddRowAsync(int templateId, CreateTemplateRowDto dto);
    Task<TemplateRowDto> UpdateRowAsync(int templateId, int rowId, UpdateTemplateRowDto dto);
    Task DeleteRowAsync(int templateId, int rowId);
    Task ReorderRowsAsync(int templateId, List<ReorderItemDto> items);
}
