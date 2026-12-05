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

        private IQueryable<AuditLogResponseDto> BuildFilteredQuery(AuditLogFilterDto filter)
        {
            var baseQuery = from a in _context.AuditLogs.AsNoTracking()
                            join u in _context.Users.AsNoTracking() on a.UserBioId equals u.UserBioId into userJoin
                            from u in userJoin.DefaultIfEmpty()
                            select new { a, UserName = u != null ? u.UserName : "System" };

            if (filter.UserBioId.HasValue && filter.UserBioId.Value > 0)
                baseQuery = baseQuery.Where(x => x.a.UserBioId == filter.UserBioId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Screen))
                baseQuery = baseQuery.Where(x => x.a.Screen == filter.Screen);

            if (filter.Action.HasValue)
                baseQuery = baseQuery.Where(x => x.a.Action == filter.Action.Value);

            if (filter.FromDate.HasValue)
            {
                var fromDate = filter.FromDate.Value.Kind == DateTimeKind.Utc
                    ? filter.FromDate.Value
                    : DateTime.SpecifyKind(filter.FromDate.Value.Date, DateTimeKind.Utc);
                baseQuery = baseQuery.Where(x => x.a.CreatedDate >= fromDate);
            }

            if (filter.ToDate.HasValue)
            {
                var rawTo = filter.ToDate.Value;
                var toUtc = rawTo.Kind == DateTimeKind.Utc
                    ? rawTo
                    : DateTime.SpecifyKind(rawTo, DateTimeKind.Utc);
                if (toUtc.TimeOfDay == TimeSpan.Zero)
                    toUtc = toUtc.Date.AddDays(1).AddTicks(-1);
                baseQuery = baseQuery.Where(x => x.a.CreatedDate <= toUtc);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                var hasBioIdTerm = int.TryParse(filter.SearchTerm.Trim(), out var bioIdTerm);
                baseQuery = baseQuery.Where(x =>
                    x.a.Description.ToLower().Contains(term) ||
                    x.a.Screen.ToLower().Contains(term) ||
                    x.UserName.ToLower().Contains(term) ||
                    (hasBioIdTerm && x.a.UserBioId == bioIdTerm));
            }

            return baseQuery.Select(x => new AuditLogResponseDto
            {
                AuditLogId = x.a.AuditLogId,
                UserBioId = x.a.UserBioId,
                UserName = x.UserName,
                Screen = x.a.Screen,
                Action = x.a.Action.ToString(),
                Description = x.a.Description,
                CreatedDate = x.a.CreatedDate
            });
        }

        public async Task<(IEnumerable<AuditLogResponseDto> Items, int TotalCount)> GetPagedAsync(AuditLogFilterDto filter)
        {
            var query = BuildFilteredQuery(filter);

            var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize < 1 ? 20 : (filter.PageSize > 200 ? 200 : filter.PageSize);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.AuditLogId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetAllForExportAsync(AuditLogFilterDto filter)
        {
            return await BuildFilteredQuery(filter)
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.AuditLogId)
                .ToListAsync();
        }
    }
}
