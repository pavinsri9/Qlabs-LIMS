using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IUserService
    {
        Task<Result<UserDTO>> CreateUserAsync(CreateUserDTO createUserDTO, int userBioId);
        Task<Result<IEnumerable<UserDTO>>> GetAllUsersAsync(UserFilterDTO filterDTO);
        Task<Result<UserDTO>> GetUserByIdAsync(int id);
        Task<Result<UserDTO>> UpdateUserAsync(int id, UpdateUserDTO userDTO);
        Task<Result> DeleteUserAsync(int id, int UserBioId);
    }
}