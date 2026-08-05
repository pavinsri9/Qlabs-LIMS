using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IMenuRoleMapService
    {
        Task<Result<List<MenuRoleMapDto>>> GetByRoleIdAsync(int roleId);
        Task<Result> SavePermissionsAsync(int roleId, List<AssignMenuPermissionDto> permissions, int UserBioId);

    }
}
