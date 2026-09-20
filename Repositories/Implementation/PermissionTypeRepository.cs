using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class PermissionTypeRepository : IPermissionTypeRepository
    {
        private readonly AppDbContext _context;

        public PermissionTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PermissionType>> AddAsync(PermissionType permissionType)
        {
            try
            {
                _context.PermissionTypes.Add(permissionType);
                await _context.SaveChangesAsync();
                return Result.Ok(permissionType);
            }
            catch (Exception ex)
            {
                return Result.Fail<PermissionType>($"Database error adding permission type: {ex.Message}");
            }
        }

        public async Task<PermissionType?> GetByIdAsync(int id)
        {
            return await _context.PermissionTypes
                .FirstOrDefaultAsync(pt => pt.Id == id && !pt.IsDelete);
        }

        public async Task<PermissionType?> GetByCodeAsync(string code)
        {
            var normalizedCode = code.Trim().ToUpperInvariant();
            return await _context.PermissionTypes
                .FirstOrDefaultAsync(pt => pt.Code == normalizedCode && !pt.IsDelete);
        }

        public async Task<IEnumerable<PermissionType>> GetAllAsync()
        {
            return await _context.PermissionTypes
                .AsNoTracking()
                .Where(pt => !pt.IsDelete)
                .OrderBy(pt => pt.Id)
                .ToListAsync();
        }

        public async Task<List<PermissionType>> GetAllActiveAsync()
        {
            return await _context.PermissionTypes
                .AsNoTracking()
                .Where(pt => !pt.IsDelete && pt.IsActive)
                .OrderBy(pt => pt.Id)
                .ToListAsync();
        }

        public async Task<bool> ExistsCodeAsync(string code, int? excludeId = null)
        {
            var normalizedCode = code.Trim().ToUpperInvariant();
            var query = _context.PermissionTypes
                .Where(pt => pt.Code == normalizedCode && !pt.IsDelete);

            if (excludeId.HasValue)
            {
                query = query.Where(pt => pt.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> IsReferencedAsync(int id)
        {
            return await _context.RoleFeaturePermissions
                .AnyAsync(rfp => rfp.PermissionTypeId == id && !rfp.IsDelete);
        }

        public async Task<Result> UpdateAsync(PermissionType permissionType)
        {
            try
            {
                _context.PermissionTypes.Update(permissionType);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Database error updating permission type: {ex.Message}");
            }
        }
    }
}
