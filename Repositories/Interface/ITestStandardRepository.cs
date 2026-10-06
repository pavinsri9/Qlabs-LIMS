using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestStandardDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ITestStandardRepository
    {
        Task<Result<TestStandard>> CreateAsync(TestStandard entity);

        Task<IEnumerable<TestStandardResponseDto>> GetAllAsync();

        Task<IEnumerable<TestStandardResponseDto>> GetDropdownAsync();

        Task<TestStandardResponseDto?> GetByIdDtoAsync(int id);

        Task<TestStandard?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(TestStandard entity);

        Task<Result> SoftDeleteAsync(TestStandard entity);
    }
}
