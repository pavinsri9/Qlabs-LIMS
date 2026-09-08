using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.API.Data;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class RoleMappingRepository : IRoleMappingRepository
    {
        private readonly AppDbContext _context;

        public RoleMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoleMapping>> GetAllAsync()
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .Where(rm => !rm.IsDelete)
                .OrderByDescending(rm => rm.Id)
                .ToListAsync();
        }

        public async Task<RoleMapping?> GetByUserAndRoleIdAsync(int userId, int roleId)
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .FirstOrDefaultAsync(rm => rm.UserId == userId && rm.RoleId == roleId && !rm.IsDelete);
        }

        public async Task<RoleMapping?> GetByIdAsync(int id)
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .FirstOrDefaultAsync(rm => rm.Id == id && !rm.IsDelete);
        }

        public async Task<IEnumerable<RoleMapping>> GetByUserIdAsync(int userId)
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .Where(rm => rm.UserId == userId && !rm.IsDelete)
                .ToListAsync();
        }

        public async Task<RoleMapping?> GetByUserIdFirstAsync(int userId)
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .FirstOrDefaultAsync(rm => rm.UserId == userId && !rm.IsDelete);
        }

        public async Task<RoleMapping?> GetByUserIdIncludingDeletedAsync(int userId)
        {
            return await _context.RoleMappings
                .Include(rm => rm.user)
                .Include(rm => rm.role)
                .FirstOrDefaultAsync(rm => rm.UserId == userId);
        }

        public async Task<Result<RoleMapping>> CreateAsync(RoleMapping roleMapping)
        {
            try
            {
                _context.RoleMappings.Add(roleMapping);
                await _context.SaveChangesAsync();
                return Result.Ok(roleMapping);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<RoleMapping>($"Database error while assigning role: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMapping>($"Unexpected error while assigning role: {ex.Message}");
            }
        }

        public async Task<Result<RoleMapping>> UpdateAsync(RoleMapping roleMapping)
        {
            try
            {
                _context.RoleMappings.Update(roleMapping);
                await _context.SaveChangesAsync();
                return Result.Ok(roleMapping);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<RoleMapping>($"Database error while updating role assignment: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMapping>($"Unexpected error while updating role assignment: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int id, int userBioId)
        {
            try
            {
                var roleMapping = await _context.RoleMappings.FirstOrDefaultAsync(rm => rm.Id == id && !rm.IsDelete);
                if (roleMapping == null)
                {
                    return Result.Fail("Role mapping not found");
                }

                roleMapping.IsDelete = true;
                roleMapping.UpdatedBy = userBioId;
                roleMapping.UpdateDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while deleting role mapping: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while deleting role mapping: {ex.Message}");
            }
        }
    }
}
