using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.FacilityTypeDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IFacilityTypeRepository
    {
        Task<Result<FacilityType>> CreateAsync(FacilityType entity);

        Task<IEnumerable<FacilityTypeResponseDto>> GetAllAsync();

        Task<IEnumerable<FacilityTypeResponseDto>> GetDropdownAsync();

        Task<FacilityTypeResponseDto?> GetByIdDtoAsync(int id);

        Task<FacilityType?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(FacilityType entity);

        Task<Result> SoftDeleteAsync(FacilityType entity);
    }
}
