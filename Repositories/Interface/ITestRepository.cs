using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ITestRepository
    {
        Task<Result<Test>> CreateAsync(Test entity);

        Task<IEnumerable<TestResponseDto>> GetAllAsync();

        Task<IEnumerable<TestResponseDto>> GetDropdownAsync();

        Task<TestResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<Test?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(Test entity);

        Task<Result> SoftDeleteAsync(Test entity);

        /// <summary>Returns true if an active (non-deleted) ReportTemplate with this ID exists.</summary>
        Task<bool> ReportTemplateExistsAsync(int reportTemplateId);
    }
}
