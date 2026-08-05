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

        public async Task<IEnumerable<RoleMapping>> GetByUserIdAsync(int userId)
        {
            return await _context.RoleMappings
                .Where(rm => rm.UserId == userId && !rm.IsDelete)
                .ToListAsync();
        }

        public async Task<RoleMapping?> GetByUserIdFirstAsync(int userId)
        {
            return await _context.RoleMappings
                .FirstOrDefaultAsync(rm => rm.UserId == userId && !rm.IsDelete);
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
    }
}
