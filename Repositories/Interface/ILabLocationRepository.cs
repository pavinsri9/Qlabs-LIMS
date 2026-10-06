using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LabLocationDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ILabLocationRepository
    {
        Task<Result<LabLocation>> CreateAsync(LabLocation entity);

        Task<IEnumerable<LabLocationResponseDto>> GetAllAsync();

        Task<IEnumerable<LabLocationResponseDto>> GetDropdownAsync();

        Task<LabLocationResponseDto?> GetByIdDtoAsync(int id);

        Task<LabLocation?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(LabLocation entity);

        Task<Result> SoftDeleteAsync(LabLocation entity);
    }
}
