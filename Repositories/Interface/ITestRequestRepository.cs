using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ITestRequestRepository
    {
        Task<Result<TestRequest>> CreateAsync(TestRequest entity);
        Task<IEnumerable<TestRequest>> GetAllAsync();
        /// <summary>
        /// Lightweight list projection — DB columns only, zero internal API calls.
        /// Use this for the list view. Use GetByIdAsync + service for full detail.
        /// </summary>
        Task<IEnumerable<TestRequestSummaryDto>> GetAllSummaryAsync();
        Task<TestRequest?> GetByIdAsync(int id, bool asNoTracking = false);
        Task<Result> UpdateAsync(TestRequest entity);
        Task<string?> GetLastBarCodeAsync();
        Task<string?> GetLastTestReportNoAsync();
        Task<List<TestReportNumberLookupDto>> GetAllTestReportNumbersAsync();
    }
}
