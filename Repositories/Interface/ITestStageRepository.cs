using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestStageDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ITestStageRepository
    {
        Task<Result<TestStage>> CreateAsync(TestStage entity);

        Task<IEnumerable<TestStageResponseDto>> GetAllAsync();

        Task<IEnumerable<TestStageResponseDto>> GetDropdownAsync();

        Task<TestStageResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<TestStage?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(TestStage entity);

        Task<Result> SoftDeleteAsync(TestStage entity);
    }
}
