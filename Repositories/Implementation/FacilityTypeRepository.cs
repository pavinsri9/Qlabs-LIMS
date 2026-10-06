using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.FacilityTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class FacilityTypeRepository : IFacilityTypeRepository
    {
        private readonly AppDbContext _context;

        public FacilityTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<FacilityType>> CreateAsync(FacilityType entity)
        {
            try
            {
                _context.FacilityTypes.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<FacilityType>(
                    $"Database error while creating facility type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<FacilityType>(
                    $"Unexpected error while creating facility type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<FacilityTypeResponseDto>> GetAllAsync()
        {
            var records = await _context.FacilityTypes
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<FacilityTypeResponseDto>> GetDropdownAsync()
        {
            var records = await _context.FacilityTypes
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.Name)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO
        // ------------------------------------------------------------------ //

        public async Task<FacilityTypeResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.FacilityTypes
                .Where(x => x.FacilityTypeId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity
        // ------------------------------------------------------------------ //

        public async Task<FacilityType?> GetByIdAsync(int id)
        {
            return await _context.FacilityTypes
                .Where(x => x.FacilityTypeId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(FacilityType entity)
        {
            try
            {
                _context.FacilityTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating facility type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating facility type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(FacilityType entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.FacilityTypes.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting facility type: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting facility type: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static FacilityTypeResponseDto MapToDto(FacilityType entity) =>
            new FacilityTypeResponseDto
            {
                FacilityTypeId = entity.FacilityTypeId,
                Facility       = entity.Facility,
                BioId          = entity.BioId,
                Name           = entity.Name,
                ContactPerson  = entity.ContactPerson,
                Email          = entity.Email,
                PhoneNumber    = entity.PhoneNumber,
                IsActive       = entity.IsActive
            };
    }
}
