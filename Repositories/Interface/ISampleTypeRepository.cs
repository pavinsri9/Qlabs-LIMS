using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.SampleTypeDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ISampleTypeRepository
    {
        Task<Result<SampleType>> CreateAsync(SampleType entity);

        Task<IEnumerable<SampleTypeResponseDto>> GetAllAsync();

        Task<IEnumerable<SampleTypeResponseDto>> GetDropdownAsync();

        Task<SampleTypeResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<SampleType?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(SampleType entity);

        Task<Result> SoftDeleteAsync(SampleType entity);
    }
}
