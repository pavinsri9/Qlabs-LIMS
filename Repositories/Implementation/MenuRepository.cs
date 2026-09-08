using Qlabs.API.Data;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class MenuRepository : IMenuRepository
    {
        private readonly AppDbContext _context;

        public MenuRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Menu>> AddAsync(Menu menu)
        {
            try
            {
                _context.Menus.Add(menu);
                await _context.SaveChangesAsync();
                return Result.Ok(menu);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Menu>($"Database error while adding menu: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Menu>($"Unexpected error while adding menu: {ex.Message}");
            }
        }

        public async Task<Menu?> GetByIdAsync(long menuId)
        {
            return await _context.Menus
                .FirstOrDefaultAsync(m => m.MenuId == menuId && !m.IsDelete);
        }

        public async Task<IEnumerable<Menu>> GetAllAsync(MenuFilterDto filter)
        {
            var query = _context.Menus.Where(m => !m.IsDelete).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.MenuName))
            {
                query = query.Where(m => m.MenuName.Contains(filter.MenuName));
            }

            if (!string.IsNullOrWhiteSpace(filter.ControllerName))
            {
                query = query.Where(m => m.ControllerName != null && m.ControllerName.Contains(filter.ControllerName));
            }

            if (filter.ParentId.HasValue)
            {
                query = query.Where(m => m.ParentId == filter.ParentId.Value);
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(m => m.IsActive == filter.IsActive.Value);
            }

            return await query.OrderBy(m => m.DisplayOrder).ToListAsync();
        }

        public async Task<List<Menu>> GetAllActiveAsync()
        {
            return await _context.Menus
                .Where(m => !m.IsDelete && m.IsActive)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
        }


        public async Task<bool> HasChildrenAsync(long menuId)
        {
            return await _context.Menus.AnyAsync(m => m.ParentId == menuId && !m.IsDelete);
        }

        public async Task<Result> UpdateAsync(Menu menu)
        {
            try
            {
                _context.Menus.Update(menu);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while updating menu: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while updating menu: {ex.Message}");
            }
        }
    }
}
