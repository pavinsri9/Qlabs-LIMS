using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Enums;
using Testing_Module.Models.Entity;

namespace Testing_Module.Repositories.Interface
{
    public interface ITestReportRepository
    {
        Task<IEnumerable<TestReport>> GetAllAsync(TestReportStatus? status = null, LabLocation? labLocation = null);
        Task<TestReport?> GetByIdWithDetailsAsync(int reportId);
        Task<TestReport?> GetByBarcodeWithDetailsAsync(string barCode);
        Task<TestReport?> GetByBarcodeOrRequestIdWithDetailsAsync(string? barCode, int? testRequestId);
        Task<TestReport?> GetByIdAsync(int reportId);
        Task<Result<TestReport>> CreateAsync(TestReport report);
        Task<Result> UpdateAsync(TestReport report);
        Task<Result> DeleteAsync(int reportId, int userBioId);
        Task<Result> SaveChangesAsync();
    }
}
