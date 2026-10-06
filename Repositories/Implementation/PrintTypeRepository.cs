using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.PrintTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class PrintTypeRepository : IPrintTypeRepository
    {
        private readonly AppDbContext _context;

        public PrintTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<PrintType>> CreateAsync(PrintType entity)
        {
            try
            {
                _context.PrintTypes.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<PrintType>(
                    $"Database error while creating print type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<PrintType>(
                    $"Unexpected error while creating print type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<PrintTypeResponseDto>> GetAllAsync()
        {
            var records = await _context.PrintTypes
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<PrintTypeResponseDto>> GetDropdownAsync()
        {
            var records = await _context.PrintTypes
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.PrintTyp)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //

        public async Task<PrintTypeResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.PrintTypes
                .Where(x => x.Id == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //

        public async Task<PrintType?> GetByIdAsync(int id)
        {
            return await _context.PrintTypes
                .Where(x => x.Id == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(PrintType entity)
        {
            try
            {
                _context.PrintTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating print type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating print type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(PrintType entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.PrintTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting print type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting print type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static PrintTypeResponseDto MapToDto(PrintType entity) =>
            new PrintTypeResponseDto
            {
                Id       = entity.Id,
                PrintTyp = entity.PrintTyp,
                IsActive = entity.IsActive
            };
    }
}
