using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.DTOs.AuthDto;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using FluentResults;

namespace Qlabs.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleMappingService _roleMappingService;
        private readonly IJwtService _jwtService;
        private readonly  IMenuRoleMapService _menuRoleMapService;

        public AuthService(
            IUserRepository userRepository,
            IRoleMappingService roleMappingService,
            IJwtService jwtService,
            IMenuRoleMapService menuRoleMapService)
        {
            _userRepository = userRepository;
            _roleMappingService = roleMappingService;
            _jwtService = jwtService;
            _menuRoleMapService = menuRoleMapService;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                var user = await _userRepository.GetByUserBioIdAsync(loginDTO.UserBioId);

                if (user == null)
                    return Result.Fail<LoginResponseDto>("User not found or is inactive.");

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(loginDTO.UserPassword, user.UserPassword))
                    return Result.Fail<LoginResponseDto>("Invalid password.");

                // Get the user's role (if assigned)
                var roleResult = await _roleMappingService.GetUserRoleAsync(user.UsersId);
                int roleId = roleResult.IsSuccess ? roleResult.Value.RoleId : 0;

                // Generate token directly
                var token = _jwtService.GenerateToken(user, roleId);

                var menuPermissionResult = await _menuRoleMapService.GetByRoleIdAsync(roleId);

                var menuPermissions = menuPermissionResult.IsSuccess && menuPermissionResult.Value != null
                    ? menuPermissionResult.Value
                        .Where(m => m.IsActive && (m.IsView || m.IsRead || m.IsAdd || m.IsEdit || m.Delete))
                        .Select(m => m.MenuId)
                        .ToList()
                    : new List<int>();

                string roleName = roleResult.IsSuccess && roleResult.Value != null ? roleResult.Value.RoleName : "Operator";

                return Result.Ok(new LoginResponseDto
                {
                    UserId = user.UsersId,
                    UserBioId = user.UserBioId,
                    UserName = user.UserName ?? string.Empty,
                    RoleName = roleName,
                    Token = token,
                    MenuPermissions = menuPermissions
                });
            }
            catch (Exception ex)
            {
                return Result.Fail<LoginResponseDto>($"Unexpected authentication error: {ex.Message}");
            }
        }

        public async Task<Result<ChangePasswordDto>> ChangePassordAsync(ChangePasswordDto changePasswordDto, int userBioId, bool isVerifyExistingPassword)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(changePasswordDto.userId);

                if (user == null)
                    return Result.Fail<ChangePasswordDto>("User not found.");

                if (isVerifyExistingPassword && !BCrypt.Net.BCrypt.Verify(changePasswordDto.Currentpassword, user.UserPassword))
                    return Result.Fail<ChangePasswordDto>("Invalid current password.");

                user.UpdateDate = DateTime.UtcNow;
                user.UpdatedBy = userBioId;

                if (!string.IsNullOrWhiteSpace(changePasswordDto.UpdatePassword))
                {
                    user.UserPassword = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.UpdatePassword);
                }

                var result = await _userRepository.UpdateAsync(user);
                if (result.IsFailed)
                {
                    return Result.Fail<ChangePasswordDto>(result.Errors);
                }

                return Result.Ok(new ChangePasswordDto
                {
                    userId = user.UsersId
                });
            }
            catch (Exception ex)
            {
                return Result.Fail<ChangePasswordDto>($"Unexpected error while changing password: {ex.Message}");
            }
        }
    }
}