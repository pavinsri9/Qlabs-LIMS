using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.LabLocationDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class LabLocationRepository : ILabLocationRepository
    {
        private readonly AppDbContext _context;

        public LabLocationRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<LabLocation>> CreateAsync(LabLocation entity)
        {
            try
            {
                _context.LabLocations.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<LabLocation>(
                    $"Database error while creating lab location: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<LabLocation>(
                    $"Unexpected error while creating lab location: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<LabLocationResponseDto>> GetAllAsync()
        {
            var records = await _context.LabLocations
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<LabLocationResponseDto>> GetDropdownAsync()
        {
            var records = await _context.LabLocations
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.LabName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO
        // ------------------------------------------------------------------ //
        public async Task<LabLocationResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.LabLocations
                .Where(x => x.LabLocationId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — RAW ENTITY
        // ------------------------------------------------------------------ //
        public async Task<LabLocation?> GetByIdAsync(int id)
        {
            return await _context.LabLocations
                .Where(x => x.LabLocationId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result> UpdateAsync(LabLocation entity)
        {
            try
            {
                _context.LabLocations.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating lab location: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating lab location: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //
        public async Task<Result> SoftDeleteAsync(LabLocation entity)
        {
            try
            {
                entity.IsDelete = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.LabLocations.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting lab location: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting lab location: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //
        private static LabLocationResponseDto MapToDto(LabLocation entity) =>
            new LabLocationResponseDto
            {
                LabLocationId    = entity.LabLocationId,
                LabName          = entity.LabName,
                ShortCode        = entity.ShortCode,
                ConcernId        = entity.ConcernId,
                ConcernAddressId = entity.ConcernAddressId,
                Email            = entity.Email,
                Phone            = entity.Phone,
                Mobile           = entity.Mobile,
                Fax              = entity.Fax,
                IsActive         = entity.IsActive
            };
    }
}
