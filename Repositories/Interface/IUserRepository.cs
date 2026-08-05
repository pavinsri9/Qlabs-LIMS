using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IUserRepository
    {
        Task<Result<Users>> CreateUserAsync(Users user);
        Task<Users?> GetByIdAsync(int id);
        Task<Users?> GetByUserBioIdAsync(int userBioId);
        Task<IEnumerable<Users>> GetAllUsersAsync(UserFilterDTO filterDTO);
        Task<Result> UpdateAsync(Users user);
    }
}