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
    public class ColorFastnessRepository : IColorFastnessRepository
    {
        private readonly AppDbContext _context;

        public ColorFastnessRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<ColorFastness>> CreateAsync(ColorFastness entity)
        {
            try
            {
                _context.ColorFastnesses.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<ColorFastness>(
                    $"Database error while creating color fastness: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorFastness>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<IEnumerable<ColorFastness>> GetAllAsync()
        {
            return await _context.ColorFastnesses
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<ColorFastness>> GetDropdownAsync()
        {
            return await _context.ColorFastnesses
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.ColorFastnessName)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ColorFastness?> GetByIdAsync(int id)
        {
            return await _context.ColorFastnesses
                .Where(x => x.ColorFastnessId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        public async Task<Result> UpdateAsync(ColorFastness entity)
        {
            try
            {
                _context.ColorFastnesses.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating color fastness: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error: {ex.Message}");
            }
        }
    }
}