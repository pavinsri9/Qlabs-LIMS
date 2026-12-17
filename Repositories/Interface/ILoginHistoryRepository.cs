using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LoginHistoryDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ILoginHistoryRepository
    {
        Task<Result<LoginHistory>> CreateAsync(LoginHistory entity);
        Task<LoginHistory?> GetActiveSessionAsync(int usersId);
        Task<LoginHistory?> GetActiveSessionOnOrBeforeAsync(int usersId, DateTime maxLoginTimeUtc);
        Task<LoginHistory?> GetByIdAsync(int loginHistoryId);
        Task<Result> UpdateAsync(LoginHistory entity);
        Task<Result> DeleteAsync(int loginHistoryId);
        Task<IEnumerable<LoginHistoryResponseDto>> GetAllAsync();
        Task<IEnumerable<LoginHistoryResponseDto>> GetByUserIdAsync(int usersId);
    }
}
