using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestMethodDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ITestMethodRepository
    {
        Task<Result<TestMethod>> CreateAsync(TestMethod entity);
        Task<IEnumerable<TestMethodResponseDto>> GetAllAsync(int? testStandardId = null);
        Task<IEnumerable<TestMethodResponseDto>> GetDropdownAsync(int? testStandardId = null);
        Task<TestMethodResponseDto?> GetByIdDtoAsync(int id);
        Task<TestMethod?> GetByIdAsync(int id);
        Task<Result> UpdateAsync(TestMethod entity);
        Task<Result> SoftDeleteAsync(TestMethod entity);
    }
}
