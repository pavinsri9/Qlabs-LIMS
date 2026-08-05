using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IRoleMappingService
    {
        Task<Result<IEnumerable<RoleMapping>>> GetUserRoleMappingsAsync(int userId);
        Task<Result<RoleMapping>> GetUserRoleAsync(int userId);
        Task<Result<RoleMapping>> AssignRoleAsync(int userId, int roleId);
    }
}
