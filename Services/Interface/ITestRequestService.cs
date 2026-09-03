using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.Enums;

namespace Qlabs.Services.Interface
{
    public interface ITestRequestService
    {
        Task<Result<TestRequestResponseDto>> CreateAsync(CreateTestRequestDto dto, int userBioId);
        Task<Result<List<TestRequestResponseDto>>> GetAllAsync();
        Task<Result<TestRequestResponseDto>> GetByIdAsync(int id);
        Task<Result<TestRequestResponseDto>> UpdateAsync(int id, UpdateTestRequestDto dto, int userBioId);
        Task<Result<TestRequestResponseDto>> UpdateStatusAsync(int id, TestRequestStatus status, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
        Task<Result<List<TestReportNumberLookupDto>>> GetAllTestReportNumbersAsync();
    }
}
