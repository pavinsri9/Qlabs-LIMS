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
        private readonly IRoleFeaturePermissionService _roleFeaturePermissionService;
        private readonly ILoginHistoryService _loginHistoryService;

        public AuthService(
            IUserRepository userRepository,
            IRoleMappingService roleMappingService,
            IJwtService jwtService,
            IRoleFeaturePermissionService roleFeaturePermissionService,
            ILoginHistoryService loginHistoryService)
        {
            _userRepository = userRepository;
            _roleMappingService = roleMappingService;
            _jwtService = jwtService;
            _roleFeaturePermissionService = roleFeaturePermissionService;
            _loginHistoryService = loginHistoryService;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginDTO loginDTO, string systemIp = "")
        {
            try
            {
                var user = await _userRepository.GetByUserBioIdAsync(loginDTO.UserBioId);

                if (user == null || !user.Status)
                    return Result.Fail<LoginResponseDto>("User not found or is inactive.");

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(loginDTO.UserPassword, user.UserPassword))
                    return Result.Fail<LoginResponseDto>("Invalid password.");

                // Get the user's role (if assigned)
                var roleResult = await _roleMappingService.GetUserRoleAsync(user.UsersId);
                int roleId = roleResult.IsSuccess ? roleResult.Value.RoleId : 0;

                // Generate token directly
                var token = _jwtService.GenerateToken(user, roleId);

                var featureIdsResult = await _roleFeaturePermissionService.GetActiveFeatureIdsByRoleIdAsync(roleId);

                var menuPermissions = featureIdsResult.IsSuccess && featureIdsResult.Value != null
                    ? featureIdsResult.Value
                    : new List<int>();

                string roleName = roleResult.IsSuccess && roleResult.Value?.RoleName != null ? roleResult.Value.RoleName : "Operator";

                // Log login history non-blockingly so authentication succeeds even if logging fails
                try
                {
                    await _loginHistoryService.LogLoginAsync(
                        user.UsersId,
                        user.UserBioId,
                        user.UserName ?? string.Empty,
                        systemIp);
                }
                catch
                {
                    // Intentionally ignored so login succeeds if history logging fails
                }

                return Result.Ok(new LoginResponseDto
                {
                    UserId = user.UsersId,
                    UserBioId = user.UserBioId,
                    UserName = user.UserName ?? string.Empty,
                    RoleName = roleName,
                    Token = token ?? string.Empty,
                    MenuPermissions = menuPermissions
                });
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return Result.Fail<LoginResponseDto>($"Unexpected authentication error: {detail}");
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