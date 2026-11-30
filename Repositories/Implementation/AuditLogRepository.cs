using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.AuditLogDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(AuditLog auditLog)
        {
            _context.AuditLogs.Add(auditLog);
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)> GetPagedAsync(AuditLogFilterDto filter)
        {
            var query = _context.AuditLogs.AsNoTracking().AsQueryable();

            if (filter.UserBioId.HasValue && filter.UserBioId.Value > 0)
                query = query.Where(a => a.UserBioId == filter.UserBioId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Screen))
                query = query.Where(a => a.Screen == filter.Screen);

            if (filter.Action.HasValue)
                query = query.Where(a => a.Action == filter.Action.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(a => a.CreatedDate >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(a => a.CreatedDate <= filter.ToDate.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(a => a.Description.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var items = await (from a in query
                               join u in _context.Users.AsNoTracking() on a.UserBioId equals u.UserBioId into userJoin
                               from u in userJoin.DefaultIfEmpty()
                               orderby a.CreatedDate descending
                               select new AuditLogResponseDto
                               {
                                   AuditLogId = a.AuditLogId,
                                   UserBioId = a.UserBioId,
                                   UserName = u != null ? u.UserName : "System",
                                   Screen = a.Screen,
                                   Action = a.Action.ToString(),
                                   Description = a.Description,
                                   CreatedDate = a.CreatedDate
                               })
                               .Skip((filter.PageNumber - 1) * filter.PageSize)
                               .Take(filter.PageSize)
                               .ToListAsync();

            return (items, totalCount);
        }
    }
}
