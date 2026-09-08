using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IRoleMappingRepository
    {
        Task<IEnumerable<RoleMapping>> GetAllAsync();
        Task<RoleMapping?> GetByUserAndRoleIdAsync(int userId, int roleId);
        Task<RoleMapping?> GetByIdAsync(int id);
        Task<IEnumerable<RoleMapping>> GetByUserIdAsync(int userId);
        Task<RoleMapping?> GetByUserIdFirstAsync(int userId);
        Task<RoleMapping?> GetByUserIdIncludingDeletedAsync(int userId);
        Task<Result<RoleMapping>> CreateAsync(RoleMapping roleMapping);
        Task<Result<RoleMapping>> UpdateAsync(RoleMapping roleMapping);
        Task<Result> DeleteAsync(int id, int userBioId);
    }
}
