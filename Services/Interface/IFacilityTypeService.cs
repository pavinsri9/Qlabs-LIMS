using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.FacilityTypeDto;

namespace Qlabs.Services.Interface
{
    public interface IFacilityTypeService
    {
        Task<Result<FacilityTypeResponseDto>> CreateAsync(CreateFacilityTypeDto dto, int userBioId);

        Task<Result<List<FacilityTypeResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<FacilityTypeResponseDto>>> GetDropdownAsync();

        Task<Result<FacilityTypeResponseDto>> GetByIdAsync(int id);

        Task<Result<FacilityTypeResponseDto>> UpdateAsync(int id, UpdateFacilityTypeDto dto, int userBioId);

        Task<Result<FacilityTypeResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
