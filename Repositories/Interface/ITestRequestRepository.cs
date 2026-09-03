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
        Task<TestRequest?> GetByIdAsync(int id);
        Task<Result> UpdateAsync(TestRequest entity);
        Task<string?> GetLastBarCodeAsync();
        Task<string?> GetLastTestReportNoAsync();
        Task<List<TestReportNumberLookupDto>> GetAllTestReportNumbersAsync();
    }
}
