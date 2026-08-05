using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IMenuRoleMapRepository
    {
        Task<List<MenuRoleMap>> GetByRoleIdAsync(long roleId);
        Task<MenuRoleMap?> GetByAllIdAsync(long roleId, long menuId);
        Task<Result> AddAsync(MenuRoleMap map);
        Task<Result> UpdateAsync(MenuRoleMap map);

        // Optimized bulk path: one tracked SELECT for the whole role,
        // one SaveChanges for the whole batch (adds + in-place updates).
        Task<List<MenuRoleMap>> GetByRoleIdTrackedAsync(long roleId);
        Task<Result> SaveBulkAsync(List<MenuRoleMap> toInsert);
    }
}