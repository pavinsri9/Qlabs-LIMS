using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.PermissionTypeDto;

namespace Qlabs.Services.Interface
{
    public interface IPermissionTypeService
    {
        Task<Result<PermissionTypeDto>> CreateAsync(CreatePermissionTypeDto dto, int userBioId);
        Task<Result<PermissionTypeDto>> GetByIdAsync(int id);
        Task<Result<IEnumerable<PermissionTypeDto>>> GetAllAsync();
        Task<Result<IEnumerable<PermissionTypeDto>>> GetDropdownAsync();
        Task<Result<PermissionTypeDto>> UpdateAsync(int id, UpdatePermissionTypeDto dto, int userBioId);
        Task<Result<PermissionTypeDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);
        Task<Result> DeleteAsync(int id, int userBioId);
    }
}
