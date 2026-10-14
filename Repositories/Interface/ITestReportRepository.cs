using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Enums;
using Testing_Module.Models.Entity;

namespace Testing_Module.Repositories.Interface
{
    public interface ITestReportRepository
    {
        Task<IEnumerable<TestReport>> GetAllAsync(TestReportStatus? status = null, int? labLocationId = null, bool? isRevision = null);
        Task<List<TestReport>> GetApprovedEligibleForRevisionAsync();
        Task<TestReport?> GetByIdWithDetailsAsync(int reportId);
        Task<TestReport?> GetByBarcodeWithDetailsAsync(string barCode, bool trackChanges = false);
        Task<TestReport?> GetByBarcodeOrRequestIdWithDetailsAsync(string? barCode, int? testRequestId, bool trackChanges = false, bool? isRevision = null);
        Task<TestReport?> GetByIdAsync(int reportId);
        Task<Result<TestReport>> CreateAsync(TestReport report);
        Task<Result> UpdateAsync(TestReport report);
        Task<Result> DeleteAsync(int reportId, int userBioId);
        Task<Result> SaveChangesAsync();
    }
}
