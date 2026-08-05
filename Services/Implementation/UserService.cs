using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using Qlabs.Models.DTOs.AuthDto;
using FluentResults;
using Microsoft.VisualBasic;

namespace Qlabs.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<UserDTO>> CreateUserAsync(CreateUserDTO createUserDTO, int UserBioId)
        {
            try
            {
                var UserExisting = await _userRepository.GetByUserBioIdAsync(createUserDTO.UserBioId);

                if (UserExisting != null)
                     return Result.Fail<UserDTO>("A user with this BioId already exists.");

                var user = new Users
                {
                    UserBioId    = createUserDTO.UserBioId,
                    UserName     = createUserDTO.Username,
                    UserPassword = BCrypt.Net.BCrypt.HashPassword(createUserDTO.UserPassword),
                    Status       = true,
                    CreatedDate  = DateTime.UtcNow
                };

                var savedUserResult = await _userRepository.CreateUserAsync(user);
                if (savedUserResult.IsFailed)
                {
                    return Result.Fail<UserDTO>(savedUserResult.Errors);
                }

                var savedUser = savedUserResult.Value;

                return Result.Ok(new UserDTO
                {
                    UserId    = savedUser.UsersId,
                    UserBioId = savedUser.UserBioId,
                    UserName  = savedUser.UserName,
                    Status    = savedUser.Status
                });
            }
            catch (Exception ex)
            {
                return Result.Fail<UserDTO>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<UserDTO>>> GetAllUsersAsync(UserFilterDTO filterDTO)
        {
            try
            {
                var users = await _userRepository.GetAllUsersAsync(filterDTO);

                var dtoList = users.Select(u => new UserDTO
                {
                    UserId    = u.UsersId,
                    UserBioId = u.UserBioId,
                    UserName  = u.UserName,
                    Status    = u.Status
                });

                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<UserDTO>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<UserDTO>> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);

                if (user == null)
                    return Result.Fail<UserDTO>("User not found");

                return Result.Ok(new UserDTO
                {
                    UserId    = user.UsersId,
                    UserBioId = user.UserBioId,
                    UserName  = user.UserName,
                    Status    = user.Status
                });
            }
            catch (Exception ex)
            {
                return Result.Fail<UserDTO>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<UserDTO>> UpdateUserAsync(int id, UpdateUserDTO userDTO)
        {
            try
            {
                var existingUser = await _userRepository.GetByIdAsync(id);

                if (existingUser == null)
                    return Result.Fail<UserDTO>("User not found");

                existingUser.UserName   = userDTO.UserName;
                existingUser.UserBioId  = userDTO.UserBioId;
                existingUser.Status     = userDTO.Status;
                existingUser.UpdateDate = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(userDTO.UserPassword))
                {
                    existingUser.UserPassword = BCrypt.Net.BCrypt.HashPassword(userDTO.UserPassword);
                }

                var updateResult = await _userRepository.UpdateAsync(existingUser);
                if (updateResult.IsFailed)
                {
                    return Result.Fail<UserDTO>(updateResult.Errors);
                }

                return Result.Ok(new UserDTO
                {
                    UserId    = existingUser.UsersId,
                    UserBioId = existingUser.UserBioId,
                    UserName  = existingUser.UserName,
                    Status    = existingUser.Status
                });
            }
            catch (Exception ex)
            {
                return Result.Fail<UserDTO>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result> DeleteUserAsync(int id, int UserBioId)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);

                if (user == null)
                    return Result.Fail("User not found");

                user.IsDelete   = true;
                user.UpdateDate = DateTime.UtcNow;
                user.UpdatedBy  = UserBioId;

                var updateResult = await _userRepository.UpdateAsync(user);
                if (updateResult.IsFailed)
                {
                    return Result.Fail(updateResult.Errors);
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error: {ex.Message}");
            }
        }
    }
}