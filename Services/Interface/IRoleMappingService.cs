using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IRoleMappingService
    {
        Task<Result<IEnumerable<RoleMappingDto>>> GetAllAsync();
        Task<Result<RoleMappingDto>> GetByUserAndRoleIdAsync(int userId, int roleId);
        Task<Result<IEnumerable<RoleMappingDto>>> GetUserRoleMappingsAsync(int userId);
        Task<Result<RoleMappingDto>> GetUserRoleAsync(int userId);
        Task<Result<RoleMappingDto>> AssignRoleAsync(int userId, int roleId, int userBioId = 0);
        Task<Result> DeleteAsync(int id, int userBioId = 0);
    }
}
