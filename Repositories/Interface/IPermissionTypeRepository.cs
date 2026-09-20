using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IPermissionTypeRepository
    {
        Task<Result<PermissionType>> AddAsync(PermissionType permissionType);
        Task<PermissionType?> GetByIdAsync(int id);
        Task<PermissionType?> GetByCodeAsync(string code);
        Task<IEnumerable<PermissionType>> GetAllAsync();
        Task<List<PermissionType>> GetAllActiveAsync();
        Task<bool> ExistsCodeAsync(string code, int? excludeId = null);
        Task<bool> IsReferencedAsync(int id);
        Task<Result> UpdateAsync(PermissionType permissionType);
    }
}
