using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ColorClassificationDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IColorClassificationRepository
    {
        Task<Result<ColorClassification>> CreateAsync(ColorClassification entity);

        Task<IEnumerable<ColorClassificationResponseDto>> GetAllAsync();

        Task<IEnumerable<ColorClassificationResponseDto>> GetDropdownAsync();

        Task<ColorClassificationResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<ColorClassification?> GetByIdAsync(int id);

        Task<bool> ExistsByNameAsync(string classificationName, int? excludeId = null);

        Task<bool> IsReferencedInTestRequestsAsync(int id);

        Task<Result> UpdateAsync(ColorClassification entity);

        Task<Result> SoftDeleteAsync(ColorClassification entity);
    }
}
