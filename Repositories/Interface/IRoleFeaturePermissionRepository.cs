using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IRoleFeaturePermissionRepository
    {
        Task<List<RoleFeaturePermission>> GetByRoleIdAsync(int roleId);
        Task<List<RoleFeaturePermission>> GetByRoleIdTrackedAsync(int roleId, bool includeDeleted = true);
        Task<RoleFeaturePermission?> GetAsync(int roleId, int featureId, int permissionTypeId);
        Task<List<int>> GetActiveFeatureIdsByRoleIdAsync(int roleId);
        Task<Result> SaveBulkTransactionalAsync(
            List<RoleFeaturePermission> toInsert,
            List<RoleFeaturePermission> toUpdate);
        Task<Result> AddAsync(RoleFeaturePermission mapping);
        Task<Result> DeleteAsync(int id, int userBioId);
    }
}
