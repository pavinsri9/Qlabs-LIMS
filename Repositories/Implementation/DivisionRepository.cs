using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.DivisionDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class DivisionRepository : IDivisionRepository
    {
        private readonly AppDbContext _context;

        public DivisionRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<Division>> CreateAsync(Division entity)
        {
            try
            {
                _context.Divisions.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Division>(
                    $"Database error while creating division: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Division>(
                    $"Unexpected error while creating division: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<DivisionResponseDto>> GetAllAsync()
        {
            var records = await _context.Divisions
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<DivisionResponseDto>> GetDropdownAsync()
        {
            var records = await _context.Divisions
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.Name)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO
        // ------------------------------------------------------------------ //

        public async Task<DivisionResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.Divisions
                .Where(x => x.DivisionId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity
        // ------------------------------------------------------------------ //

        public async Task<Division?> GetByIdAsync(int id)
        {
            return await _context.Divisions
                .Where(x => x.DivisionId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(Division entity)
        {
            try
            {
                _context.Divisions.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating division: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating division: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(Division entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.Divisions.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting division: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting division: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static DivisionResponseDto MapToDto(Division entity) =>
            new DivisionResponseDto
            {
                DivisionId    = entity.DivisionId,
                Category      = entity.Category,
                BioId         = entity.BioId,
                Name          = entity.Name,
                ContactPerson = entity.ContactPerson,
                Email         = entity.Email,
                PhoneNumber   = entity.PhoneNumber,
                IsActive      = entity.IsActive
            };
    }
}
