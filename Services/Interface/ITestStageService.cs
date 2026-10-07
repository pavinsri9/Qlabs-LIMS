using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestStageDto;

namespace Qlabs.Services.Interface
{
    public interface ITestStageService
    {
        Task<Result<TestStageResponseDto>> CreateAsync(CreateTestStageDto dto, int userBioId);

        Task<Result<List<TestStageResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<TestStageResponseDto>>> GetDropdownAsync();

        Task<Result<TestStageResponseDto>> GetByIdAsync(int id);

        Task<Result<TestStageResponseDto>> UpdateAsync(int id, UpdateTestStageDto dto, int userBioId);

        Task<Result<TestStageResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
