using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Implementation
{
    public interface IRoleService
    {
        Task<Result> CreateRoleAsync(CreateRoleDTOs dTOs, int UserBioId);
        Task<Result<RoleDto>> GetByIdAsync(int roleId);
        Task<Result<IEnumerable<RoleDto>>> RoleFilterAsync(RoleFilterDto dtos);
        Task<Result<RoleDto>> UpdateRoleAsync(int roleId, RoleDto udto, int UserBioId);
        Task<Result> DeleteRoleAsync(int roleId, int UserBioId);
    }
}