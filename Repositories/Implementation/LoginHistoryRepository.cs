using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.LoginHistoryDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class LoginHistoryRepository : ILoginHistoryRepository
    {
        private readonly AppDbContext _context;

        public LoginHistoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<LoginHistory>> CreateAsync(LoginHistory entity)
        {
            try
            {
                _context.LoginHistories.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<LoginHistory>(
                    $"Database error while creating login history: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<LoginHistory>(
                    $"Unexpected error while creating login history: {ex.Message}");
            }
        }

        public async Task<LoginHistory?> GetActiveSessionAsync(int usersId)
        {
            return await _context.LoginHistories
                .Where(l => l.UsersId == usersId && l.LogoutDateTime == null)
                .OrderByDescending(l => l.LoginDateTime)
                .FirstOrDefaultAsync();
        }

        public async Task<LoginHistory?> GetActiveSessionOnOrBeforeAsync(int usersId, DateTime maxLoginTimeUtc)
        {
            return await _context.LoginHistories
                .Where(l => l.UsersId == usersId && l.LogoutDateTime == null && l.LoginDateTime <= maxLoginTimeUtc)
                .OrderByDescending(l => l.LoginDateTime)
                .FirstOrDefaultAsync();
        }

        public async Task<LoginHistory?> GetByIdAsync(int loginHistoryId)
        {
            return await _context.LoginHistories
                .FirstOrDefaultAsync(l => l.LoginHistoryId == loginHistoryId);
        }

        public async Task<Result> UpdateAsync(LoginHistory entity)
        {
            try
            {
                _context.LoginHistories.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating login history: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating login history: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int loginHistoryId)
        {
            try
            {
                var entity = await _context.LoginHistories
                    .FirstOrDefaultAsync(l => l.LoginHistoryId == loginHistoryId);

                if (entity == null)
                    return Result.Fail("Login history record not found.");

                _context.LoginHistories.Remove(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting login history: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting login history: {ex.Message}");
            }
        }

        public async Task<IEnumerable<LoginHistoryResponseDto>> GetAllAsync()
        {
            var now = DateTime.UtcNow;

            var logs = await _context.LoginHistories
                .AsNoTracking()
                .OrderByDescending(l => l.LoginDateTime)
                .ToListAsync();

            return logs.Select(l => MapToDto(l, now)).ToList();
        }

        public async Task<IEnumerable<LoginHistoryResponseDto>> GetByUserIdAsync(int usersId)
        {
            var now = DateTime.UtcNow;

            var logs = await _context.LoginHistories
                .AsNoTracking()
                .Where(l => l.UsersId == usersId)
                .OrderByDescending(l => l.LoginDateTime)
                .ToListAsync();

            return logs.Select(l => MapToDto(l, now)).ToList();
        }

        private static LoginHistoryResponseDto MapToDto(LoginHistory l, DateTime now)
        {
            // Active when LogoutDateTime is null
            var endTime = l.LogoutDateTime ?? now;
            var duration = endTime >= l.LoginDateTime ? endTime - l.LoginDateTime : TimeSpan.Zero;

            return new LoginHistoryResponseDto
            {
                LoginHistoryId = l.LoginHistoryId,
                UsersId = l.UsersId,
                UserBioId = l.UserBioId,
                UserName = l.UserName,
                LoginDateTime = l.LoginDateTime,
                LogoutDateTime = l.LogoutDateTime,
                LogoutType = l.LogoutType.HasValue ? l.LogoutType.Value.ToString() : null,
                SystemIP = l.SystemIP,
                Duration = FormatDuration(duration)
            };
        }

        private static string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalDays >= 1)
                return $"{(int)duration.TotalDays}d {duration.Hours}h {duration.Minutes}m";

            if (duration.TotalHours >= 1)
                return $"{(int)duration.TotalHours}h {duration.Minutes}m {duration.Seconds}s";

            if (duration.TotalMinutes >= 1)
                return $"{(int)duration.TotalMinutes}m {duration.Seconds}s";

            return $"{duration.Seconds}s";
        }
    }
}
