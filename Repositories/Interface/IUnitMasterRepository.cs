using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.UnitMasterDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IUnitMasterRepository
    {
        Task<Result<UnitMaster>> CreateAsync(UnitMaster entity);
        Task<IEnumerable<UnitMasterResponseDto>> GetAllAsync();
        Task<UnitMasterResponseDto?> GetByIdDtoAsync(int id);
        Task<UnitMaster?> GetByIdAsync(int id);
        Task<Result> UpdateAsync(UnitMaster entity);
        Task<Result> SoftDeleteAsync(UnitMaster entity);
    }
}
