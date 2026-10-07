using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestMethodDto;

namespace Qlabs.Services.Interface
{
    public interface ITestMethodService
    {
        Task<Result<TestMethodResponseDto>> CreateAsync(CreateTestMethodDto dto, int userBioId);
        Task<Result<List<TestMethodResponseDto>>> GetAllAsync(int? testStandardId = null);
        Task<Result<List<TestMethodResponseDto>>> GetDropdownAsync(int? testStandardId = null);
        Task<Result<TestMethodResponseDto>> GetByIdAsync(int id);
        Task<Result<TestMethodResponseDto>> UpdateAsync(int id, UpdateTestMethodDto dto, int userBioId);
        Task<Result<TestMethodResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
