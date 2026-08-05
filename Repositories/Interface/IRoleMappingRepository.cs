using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IRoleMappingRepository
    {
        Task<IEnumerable<RoleMapping>> GetByUserIdAsync(int userId);
        Task<RoleMapping?> GetByUserIdFirstAsync(int userId);
        Task<Result<RoleMapping>> CreateAsync(RoleMapping roleMapping);
        Task<Result<RoleMapping>> UpdateAsync(RoleMapping roleMapping);
    }
}
