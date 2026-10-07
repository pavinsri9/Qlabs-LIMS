using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestDto;

namespace Qlabs.Services.Interface
{
    public interface ITestService
    {
        Task<Result<TestResponseDto>> CreateAsync(CreateTestDto dto, int userBioId);

        Task<Result<List<TestResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<TestResponseDto>>> GetDropdownAsync();

        Task<Result<TestResponseDto>> GetByIdAsync(int id);

        Task<Result<TestResponseDto>> UpdateAsync(int id, UpdateTestDto dto, int userBioId);

        Task<Result<TestResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
