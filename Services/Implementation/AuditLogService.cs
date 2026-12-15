using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.AuditLogDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogRepository _repository;
        private readonly ICurrentUserService _currentUserService;

        public AuditLogService(
            AppDbContext context,
            IAuditLogRepository repository,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _repository = repository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result<T>>> operation)
        {
            return await ExecuteWithAuditAsync(
                userBioId,
                screen,
                action,
                _ => description,
                operation
            );
        }

        public async Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            Func<T, string> descriptionFactory,
            Func<Task<Result<T>>> operation)
        {
            return await ExecuteWithAuditAsync(
                userBioId,
                screen,
                action,
                val => Task.FromResult(descriptionFactory(val)),
                operation);
        }

        public async Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            Func<T, Task<string>> asyncDescriptionFactory,
            Func<Task<Result<T>>> operation)
        {
            var effectiveBioId = userBioId > 0 ? userBioId : _currentUserService.UserBioId;
            var ownsTransaction = _context.Database.CurrentTransaction == null;
            await using var transaction = ownsTransaction
                ? await _context.Database.BeginTransactionAsync()
                : null;
            try
            {
                var opResult = await operation();
                if (opResult.IsFailed)
                {
                    if (transaction != null)
                        await transaction.RollbackAsync();
                    return opResult;
                }

                var description = await asyncDescriptionFactory(opResult.Value);

                var audit = new AuditLog
                {
                    UserBioId = effectiveBioId,
                    Screen = screen,
                    Action = action,
                    Description = description,
                    CreatedDate = DateTime.UtcNow
                };

                _context.AuditLogs.Add(audit);
                await _context.SaveChangesAsync();

                if (transaction != null)
                    await transaction.CommitAsync();
                return opResult;
            }
            catch (Exception ex)
            {
                if (transaction != null)
                    await transaction.RollbackAsync();
                return Result.Fail<T>($"Operation or audit logging failed and all changes were rolled back: {ex.Message}");
            }
        }

        public async Task<Result> ExecuteWithAuditAsync(
            int userBioId,
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result>> operation)
        {
            return await ExecuteWithAuditAsync(
                userBioId,
                screen,
                action,
                () => Task.FromResult(description),
                operation);
        }

        public async Task<Result> ExecuteWithAuditAsync(
            int userBioId,
            string screen,
            AuditAction action,
            Func<Task<string>> asyncDescriptionFactory,
            Func<Task<Result>> operation)
        {
            var effectiveBioId = userBioId > 0 ? userBioId : _currentUserService.UserBioId;
            var ownsTransaction = _context.Database.CurrentTransaction == null;
            await using var transaction = ownsTransaction
                ? await _context.Database.BeginTransactionAsync()
                : null;
            try
            {
                var opResult = await operation();
                if (opResult.IsFailed)
                {
                    if (transaction != null)
                        await transaction.RollbackAsync();
                    return opResult;
                }

                var description = await asyncDescriptionFactory();

                var audit = new AuditLog
                {
                    UserBioId = effectiveBioId,
                    Screen = screen,
                    Action = action,
                    Description = description,
                    CreatedDate = DateTime.UtcNow
                };

                _context.AuditLogs.Add(audit);
                await _context.SaveChangesAsync();

                if (transaction != null)
                    await transaction.CommitAsync();
                return opResult;
            }
            catch (Exception ex)
            {
                if (transaction != null)
                    await transaction.RollbackAsync();
                return Result.Fail($"Operation or audit logging failed and all changes were rolled back: {ex.Message}");
            }
        }

        public async Task<Result> LogDirectAsync(
            int userBioId,
            string screen,
            AuditAction action,
            string description)
        {
            try
            {
                var effectiveBioId = userBioId > 0 ? userBioId : _currentUserService.UserBioId;
                var audit = new AuditLog
                {
                    UserBioId = effectiveBioId,
                    Screen = screen,
                    Action = action,
                    Description = description,
                    CreatedDate = DateTime.UtcNow
                };

                await _repository.AddAsync(audit);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Failed to record audit log: {ex.Message}");
            }
        }

        public async Task<Result<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)>> GetPagedLogsAsync(AuditLogFilterDto filter)
        {
            try
            {
                var result = await _repository.GetPagedAsync(filter);
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.Fail<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)>($"Failed to retrieve audit logs: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<AuditLogResponseDto>>> GetExportLogsAsync(AuditLogFilterDto filter)
        {
            try
            {
                var items = await _repository.GetAllForExportAsync(filter);
                return Result.Ok(items);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<AuditLogResponseDto>>($"Failed to export audit logs: {ex.Message}");
            }
        }
    }
}
