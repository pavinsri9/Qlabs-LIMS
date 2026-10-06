using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.ApplicantDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class ApplicantRepository : IApplicantRepository
    {
        private readonly AppDbContext _context;

        public ApplicantRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<Applicant>> CreateAsync(Applicant entity)
        {
            try
            {
                _context.Applicants.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Applicant>(
                    $"Database error while creating applicant: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Applicant>(
                    $"Unexpected error while creating applicant: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<ApplicantResponseDto>> GetAllAsync()
        {
            var records = await _context.Applicants
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //
        public async Task<IEnumerable<ApplicantResponseDto>> GetDropdownAsync()
        {
            var records = await _context.Applicants
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.ApplicantName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO
        // ------------------------------------------------------------------ //
        public async Task<ApplicantResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.Applicants
                .Where(x => x.ApplicantId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — RAW ENTITY
        // ------------------------------------------------------------------ //
        public async Task<Applicant?> GetByIdAsync(int id)
        {
            return await _context.Applicants
                .Where(x => x.ApplicantId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result> UpdateAsync(Applicant entity)
        {
            try
            {
                _context.Applicants.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating applicant: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating applicant: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //
        public async Task<Result> SoftDeleteAsync(Applicant entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.Applicants.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting applicant: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting applicant: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //
        private static ApplicantResponseDto MapToDto(Applicant entity) =>
            new ApplicantResponseDto
            {
                ApplicantId   = entity.ApplicantId,
                ApplicantName = entity.ApplicantName,
                Email         = entity.Email,
                ContactNumber = entity.ContactNumber,
                IsActive      = entity.IsActive
            };
    }
}
