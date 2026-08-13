using FluentResults;
using Testing_Module.Models.Entity;
using Testing_Module.Models.Enums;

namespace Testing_Module.Repositories.Interface;

public interface ITestReportRepository
{
    Task<IEnumerable<TestReport>> GetAllAsync(int? templateId = null, ReportStatus? status = null);
    Task<TestReport?> GetByIdWithDetailsAsync(int reportId);
    Task<TestReport?> GetByIdAsync(int reportId);
    Task<Result<TestReport>> CreateAsync(TestReport report);
    Task<Result> UpdateAsync(TestReport report);
    Task<Result> DeleteAsync(int reportId);
    Task<Result> SaveChangesAsync();
}
