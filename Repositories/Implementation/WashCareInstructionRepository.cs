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
    public class WashCareInstructionRepository : IWashCareInstructionRepository
    {
        private readonly AppDbContext _context;

        public WashCareInstructionRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<WashCareInstruction>> CreateAsync(WashCareInstruction entity)
        {
            try
            {
                _context.WashCareInstructions.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<WashCareInstruction>(
                    $"Database error while creating wash care instruction: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<WashCareInstruction>(
                    $"Unexpected error while creating wash care instruction: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<WashCareInstruction>> GetAllAsync()
        {
            return await _context.WashCareInstructions
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<WashCareInstruction>> GetDropdownAsync(int? groupId = null)
        {
            var query = _context.WashCareInstructions
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.WashCareInstructionName)
                .AsNoTracking();

            if (groupId.HasValue && groupId.Value > 0)
            {
                query = query.Where(x => x.GroupId == groupId.Value);
            }

            return await query.ToListAsync();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<WashCareInstruction?> GetByIdAsync(int id)
        {
            return await _context.WashCareInstructions
                .Where(x => x.WashCareInstructionId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE (Used for both updates and soft-delete)
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(WashCareInstruction entity)
        {
            try
            {
                _context.WashCareInstructions.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating wash care instruction: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating wash care instruction: {ex.Message}");
            }
        }
    }
}
