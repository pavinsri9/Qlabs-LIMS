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
    public class RoleFeaturePermissionRepository : IRoleFeaturePermissionRepository
    {
        private readonly AppDbContext _context;

        public RoleFeaturePermissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoleFeaturePermission>> GetByRoleIdAsync(int roleId)
        {
            return await _context.RoleFeaturePermissions
                .AsNoTracking()
                .Include(rfp => rfp.Feature)
                .Include(rfp => rfp.PermissionType)
                .Where(rfp => rfp.RoleId == roleId && rfp.IsActive && !rfp.IsDelete)
                .ToListAsync();
        }

        public async Task<List<RoleFeaturePermission>> GetByRoleIdTrackedAsync(int roleId, bool includeDeleted = true)
        {
            IQueryable<RoleFeaturePermission> query = _context.RoleFeaturePermissions;

            if (includeDeleted)
            {
                query = query.IgnoreQueryFilters();
            }

            return await query
                .Where(rfp => rfp.RoleId == roleId)
                .ToListAsync();
        }

        public async Task<RoleFeaturePermission?> GetAsync(int roleId, int featureId, int permissionTypeId)
        {
            return await _context.RoleFeaturePermissions
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(rfp => rfp.RoleId == roleId && rfp.FeatureId == featureId && rfp.PermissionTypeId == permissionTypeId);
        }

        public async Task<List<int>> GetActiveFeatureIdsByRoleIdAsync(int roleId)
        {
            return await _context.RoleFeaturePermissions
                .AsNoTracking()
                .Where(rfp => rfp.RoleId == roleId && rfp.IsActive && !rfp.IsDelete)
                .Select(rfp => rfp.FeatureId)
                .Distinct()
                .ToListAsync();
        }

        public async Task<Result> SaveBulkTransactionalAsync(
            List<RoleFeaturePermission> toInsert,
            List<RoleFeaturePermission> toUpdate)
        {
            var ownsTransaction = _context.Database.CurrentTransaction == null;
            await using var transaction = ownsTransaction
                ? await _context.Database.BeginTransactionAsync()
                : null;
            try
            {
                if (toInsert != null && toInsert.Count > 0)
                {
                    await _context.RoleFeaturePermissions.AddRangeAsync(toInsert);
                }

                if (toUpdate != null && toUpdate.Count > 0)
                {
                    _context.RoleFeaturePermissions.UpdateRange(toUpdate);
                }

                await _context.SaveChangesAsync();

                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }
                return Result.Fail($"Database transaction error saving permissions: {ex.Message}");
            }
        }

        public async Task<Result> AddAsync(RoleFeaturePermission mapping)
        {
            try
            {
                _context.RoleFeaturePermissions.Add(mapping);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Database error adding permission mapping: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int id, int userBioId)
        {
            try
            {
                var mapping = await _context.RoleFeaturePermissions.FindAsync(id);
                if (mapping == null)
                    return Result.Fail("Permission mapping not found.");

                mapping.IsDelete = true;
                mapping.IsActive = false;
                mapping.UpdatedBy = userBioId;
                mapping.UpdateDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Database error deleting permission mapping: {ex.Message}");
            }
        }
    }
}
