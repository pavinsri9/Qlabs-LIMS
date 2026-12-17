using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LoginHistoryDto;
using Qlabs.Models.Enums;

namespace Qlabs.Services.Interface
{
    public interface ILoginHistoryService
    {
        Task<Result> LogLoginAsync(int usersId, int userBioId, string userName, string systemIp);
        Task<Result> LogLogoutAsync(int usersId, LogoutType logoutType);
        Task<Result<IEnumerable<LoginHistoryResponseDto>>> GetAllAsync();
        Task<Result<IEnumerable<LoginHistoryResponseDto>>> GetByUserIdAsync(int usersId);
        Task<Result> DeleteAsync(int loginHistoryId);
    }
}
