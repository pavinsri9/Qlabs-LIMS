using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.RoleFeaturePermissionDto;

namespace Qlabs.Services.Interface
{
    public interface IRoleFeaturePermissionService
    {
        Task<Result<List<RolePermissionMatrixDto>>> GetRolePermissionMatrixAsync(int roleId);
        Task<Result> BulkAssignPermissionsAsync(int roleId, List<BulkAssignRolePermissionsDto> permissions, int userBioId);
        Task<Result<RoleFeaturePermissionDto>> AssignPermissionAsync(int roleId, int featureId, int permissionTypeId, int userBioId);
        Task<Result> RevokePermissionAsync(int roleId, int featureId, int permissionTypeId, int userBioId);
        Task<Result<List<int>>> GetActiveFeatureIdsByRoleIdAsync(int roleId);
    }
}
