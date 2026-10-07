using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;
using Qlabs.Models.DTOs.RoleDTO;

namespace Qlabs.Services.Implementation
{
    public interface IRoleService
    {
        Task<Result> CreateRoleAsync(CreateRoleDTOs dTOs, int UserBioId);
        Task<Result<RoleDto>> GetByIdAsync(int roleId);
        Task<Result<IEnumerable<RoleDto>>> RoleFilterAsync(RoleFilterDto dtos);
        Task<Result<IEnumerable<RoleDropdownDto>>> GetDropdownAsync();
        Task<Result<RoleDto>> UpdateRoleAsync(int roleId, RoleDto udto, int UserBioId);
        Task<Result<RoleDto>> UpdateStatusAsync(int roleId, bool? isActive, int UserBioId);
        Task<Result> DeleteRoleAsync(int roleId, int UserBioId);
    }
}