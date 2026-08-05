using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.UnitMasterDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class UnitMasterRepository : IUnitMasterRepository
    {
        private readonly AppDbContext _context;

        public UnitMasterRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<UnitMaster>> CreateAsync(UnitMaster entity)
        {
            try
            {
                _context.UnitMasters.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<UnitMaster>(
                    $"Database error while creating unit: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<UnitMaster>(
                    $"Unexpected error while creating unit: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<UnitMasterResponseDto>> GetAllAsync()
        {
            var records = await _context.UnitMasters
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //
        public async Task<UnitMasterResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.UnitMasters
                .Where(x => x.PId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //
        public async Task<UnitMaster?> GetByIdAsync(int id)
        {
            return await _context.UnitMasters
                .Where(x => x.PId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result> UpdateAsync(UnitMaster entity)
        {
            try
            {
                _context.UnitMasters.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating unit: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating unit: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //
        public async Task<Result> SoftDeleteAsync(UnitMaster entity)
        {
            try
            {
                entity.IsDelete = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.UnitMasters.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting unit: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting unit: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //
        private static UnitMasterResponseDto MapToDto(UnitMaster entity) =>
            new UnitMasterResponseDto
            {
                PId = entity.PId,
                UnitName = entity.UnitName,
                Symbol = entity.Symbol
            };
    }
}
