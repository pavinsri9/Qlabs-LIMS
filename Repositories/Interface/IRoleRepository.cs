using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.API.Models.Entites;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IRoleRepository
    {
        Task<Result<Role>> AddAsync(Role role);
        Task<Role?> GetByIdAsync(int id);
        Task<IEnumerable<Role>> GetAllAsync(RoleFilterDto roleFilterDto);
        Task<Result> UpdateAsync(Role role);
    }
}