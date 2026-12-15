using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.AuditLogDto;
using Qlabs.Models.Enums;

namespace Qlabs.Services.Interface
{
    public interface IAuditLogService
    {
        Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result<T>>> operation);

        Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            Func<T, string> descriptionFactory,
            Func<Task<Result<T>>> operation);

        Task<Result<T>> ExecuteWithAuditAsync<T>(
            int userBioId,
            string screen,
            AuditAction action,
            Func<T, Task<string>> asyncDescriptionFactory,
            Func<Task<Result<T>>> operation);

        Task<Result> ExecuteWithAuditAsync(
            int userBioId,
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result>> operation);

        Task<Result> ExecuteWithAuditAsync(
            int userBioId,
            string screen,
            AuditAction action,
            Func<Task<string>> asyncDescriptionFactory,
            Func<Task<Result>> operation);

        Task<Result> LogDirectAsync(
            int userBioId,
            string screen,
            AuditAction action,
            string description);

        Task<Result<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)>> GetPagedLogsAsync(AuditLogFilterDto filter);
        Task<Result<IEnumerable<AuditLogResponseDto>>> GetExportLogsAsync(AuditLogFilterDto filter);
    }
}
