using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.SampleTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class SampleTypeRepository : ISampleTypeRepository
    {
        private readonly AppDbContext _context;

        public SampleTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<SampleType>> CreateAsync(SampleType entity)
        {
            try
            {
                _context.SampleTypes.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<SampleType>(
                    $"Database error while creating sample type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<SampleType>(
                    $"Unexpected error while creating sample type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<SampleTypeResponseDto>> GetAllAsync()
        {
            var records = await _context.SampleTypes
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<SampleTypeResponseDto>> GetDropdownAsync()
        {
            var records = await _context.SampleTypes
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.SampleName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //

        public async Task<SampleTypeResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.SampleTypes
                .Where(x => x.SampleId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //

        public async Task<SampleType?> GetByIdAsync(int id)
        {
            return await _context.SampleTypes
                .Where(x => x.SampleId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(SampleType entity)
        {
            try
            {
                _context.SampleTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating sample type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating sample type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(SampleType entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.SampleTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting sample type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting sample type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static SampleTypeResponseDto MapToDto(SampleType entity) =>
            new SampleTypeResponseDto
            {
                SampleId   = entity.SampleId,
                SampleName = entity.SampleName,
                IsActive   = entity.IsActive
            };
    }
}
