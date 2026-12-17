using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LoginHistoryDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class LoginHistoryService : ILoginHistoryService
    {
        private readonly ILoginHistoryRepository _loginHistoryRepository;

        public LoginHistoryService(ILoginHistoryRepository loginHistoryRepository)
        {
            _loginHistoryRepository = loginHistoryRepository;
        }

        public async Task<Result> LogLoginAsync(int usersId, int userBioId, string userName, string systemIp)
        {
            try
            {
                var log = new LoginHistory
                {
                    UsersId = usersId,
                    UserBioId = userBioId,
                    UserName = userName,
                    LoginDateTime = DateTime.UtcNow,
                    LogoutDateTime = null,
                    LogoutType = null,
                    SystemIP = systemIp ?? string.Empty
                };

                var result = await _loginHistoryRepository.CreateAsync(log);
                if (result.IsFailed)
                    return Result.Fail(result.Errors);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while logging login history: {ex.Message}");
            }
        }

        public async Task<Result> LogLogoutAsync(int usersId, LogoutType logoutType)
        {
            try
            {
                var activeSession = await _loginHistoryRepository.GetActiveSessionAsync(usersId);

                if (activeSession == null)
                    return Result.Ok();

                activeSession.LogoutDateTime = DateTime.UtcNow;
                activeSession.LogoutType = logoutType;

                var result = await _loginHistoryRepository.UpdateAsync(activeSession);
                if (result.IsFailed)
                    return Result.Fail(result.Errors);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while logging logout history: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<LoginHistoryResponseDto>>> GetAllAsync()
        {
            try
            {
                var logs = await _loginHistoryRepository.GetAllAsync();
                return Result.Ok(logs);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<LoginHistoryResponseDto>>(
                    $"Unexpected error while retrieving login histories: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<LoginHistoryResponseDto>>> GetByUserIdAsync(int usersId)
        {
            try
            {
                var logs = await _loginHistoryRepository.GetByUserIdAsync(usersId);
                return Result.Ok(logs);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<LoginHistoryResponseDto>>(
                    $"Unexpected error while retrieving user login histories: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int loginHistoryId)
        {
            try
            {
                return await _loginHistoryRepository.DeleteAsync(loginHistoryId);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while deleting login history: {ex.Message}");
            }
        }
    }
}
