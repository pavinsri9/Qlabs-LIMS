using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.UnitMasterDto;

namespace Qlabs.Services.Interface
{
    public interface IUnitMasterService
    {
        Task<Result<UnitMasterResponseDto>> CreateAsync(CreateUnitMasterDto dto, int userBioId);
        Task<Result<List<UnitMasterResponseDto>>> GetAllAsync();
        Task<Result<UnitMasterResponseDto>> GetByIdAsync(int id);
        Task<Result<UnitMasterResponseDto>> UpdateAsync(int id, UpdateUnitMasterDto dto, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
