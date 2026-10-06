using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.LevelDto;
using Qlabs.Repositories.Interface;
using Qlabs_Api_main.Models.Entity;

namespace Qlabs.Repositories.Implementation
{
    public class LevelRepository : ILevelRepository
    {
        private readonly AppDbContext _context;

        public LevelRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<Level>> CreateAsync(Level entity)
        {
            try
            {
                _context.Levels.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Level>(
                    $"Database error while creating level: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Level>(
                    $"Unexpected error while creating level: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<LevelResponseDto>> GetAllAsync()
        {
            var records = await _context.Levels
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<LevelResponseDto>> GetDropdownAsync()
        {
            var records = await _context.Levels
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.LevelName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //
        public async Task<LevelResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.Levels
                .Where(x => x.LevelId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //
        public async Task<Level?> GetByIdAsync(int id)
        {
            return await _context.Levels
                .Where(x => x.LevelId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result> UpdateAsync(Level entity)
        {
            try
            {
                _context.Levels.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating level: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating level: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //
        public async Task<Result> SoftDeleteAsync(Level entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.Levels.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting level: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting level: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //
        private static LevelResponseDto MapToDto(Level entity) =>
            new LevelResponseDto
            {
                LevelId   = entity.LevelId,
                LevelName = entity.LevelName,
                IsActive  = entity.IsActive
            };
    }
}