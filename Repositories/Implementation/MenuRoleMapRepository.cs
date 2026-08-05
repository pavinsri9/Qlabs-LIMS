using Qlabs.API.Data;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class MenuRoleMapRepository : IMenuRoleMapRepository
    {
        private readonly AppDbContext _context;

        public MenuRoleMapRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MenuRoleMap>> GetByRoleIdAsync(long roleId)
        {
            return await _context.MenuRoleMaps
                .Include(m => m.Menu)
                .Where(m => m.RoleId == roleId && !m.IsDelete)
                .ToListAsync();
        }

        public async Task<MenuRoleMap?> GetByAllIdAsync(long roleId, long menuId)
        {
            return await _context.MenuRoleMaps
                .FirstOrDefaultAsync(m => m.RoleId == roleId && m.MenuId == menuId && !m.IsDelete);
        }

        public async Task<Result> AddAsync(MenuRoleMap map)
        {
            try
            {
                _context.MenuRoleMaps.Add(map);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while adding menu role map: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while adding menu role map: {ex.Message}");
            }
        }

        public async Task<Result> UpdateAsync(MenuRoleMap map)
        {
            try
            {
                _context.MenuRoleMaps.Update(map);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while updating menu role map: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while updating menu role map: {ex.Message}");
            }
        }

        // Loads every existing row for a role in ONE query, tracked by EF.
        // No .Include(Menu) here on purpose - the caller only needs to mutate
        // permission flags, not render menu names, so we skip the join.
        public async Task<List<MenuRoleMap>> GetByRoleIdTrackedAsync(long roleId)
        {
            return await _context.MenuRoleMaps
                .Where(m => m.RoleId == roleId && !m.IsDelete)
                .ToListAsync();
        }

        // Persists a whole batch in ONE SaveChanges call.
        // Updates aren't passed in here at all - since they came from
        // GetByRoleIdTrackedAsync, EF's change tracker already knows about
        // any property mutations the caller made and will include them
        // in the same SaveChanges/transaction as the new inserts.
        public async Task<Result> SaveBulkAsync(List<MenuRoleMap> toInsert)
        {
            try
            {
                if (toInsert.Count > 0)
                {
                    _context.MenuRoleMaps.AddRange(toInsert);
                }

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while saving menu role maps: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while saving menu role maps: {ex.Message}");
            }
        }
    }
}