using FluentResults;
using Testing_Module.Models.Entity;

namespace Testing_Module.Repositories.Interface;

public interface IReportTemplateRepository
{
    Task<IEnumerable<ReportTemplate>> GetAllAsync(bool? isActive = null);
    Task<ReportTemplate?> GetByIdAsync(int id);
    Task<ReportTemplate?> GetByIdWithDetailsAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    Task<Result<ReportTemplate>> CreateAsync(ReportTemplate template);
    Task<Result> UpdateAsync(ReportTemplate template);
    Task<Result> DeleteAsync(int id);
    Task<Result> SaveChangesAsync();
}
