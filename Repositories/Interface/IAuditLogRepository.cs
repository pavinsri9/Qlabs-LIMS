using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs.AuditLogDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IAuditLogRepository
    {
        void Add(AuditLog auditLog);
        Task AddAsync(AuditLog auditLog);
        Task<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)> GetPagedAsync(AuditLogFilterDto filter);
        Task<IEnumerable<AuditLogResponseDto>> GetAllForExportAsync(AuditLogFilterDto filter);
    }
}
