using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestStandardDto;

namespace Qlabs.Services.Interface
{
    public interface ITestStandardService
    {
        Task<Result<TestStandardResponseDto>> CreateAsync(CreateTestStandardDto dto, int userBioId);

        Task<Result<List<TestStandardResponseDto>>> GetAllAsync();

        Task<Result<List<TestStandardResponseDto>>> GetDropdownAsync();

        Task<Result<TestStandardResponseDto>> GetByIdAsync(int id);

        Task<Result<TestStandardResponseDto>> UpdateAsync(int id, UpdateTestStandardDto dto, int userBioId);

        Task<Result<TestStandardResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
