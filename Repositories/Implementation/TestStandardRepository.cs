using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestStandardDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class TestStandardRepository : ITestStandardRepository
    {
        private readonly AppDbContext _context;

        public TestStandardRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestStandard>> CreateAsync(TestStandard entity)
        {
            try
            {
                _context.TestStandards.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<TestStandard>(
                    $"Database error while creating test standard: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestStandard>(
                    $"Unexpected error while creating test standard: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<TestStandardResponseDto>> GetAllAsync()
        {
            var records = await _context.TestStandards
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<TestStandardResponseDto>> GetDropdownAsync()
        {
            var records = await _context.TestStandards
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.TestStandardName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO
        // ------------------------------------------------------------------ //

        public async Task<TestStandardResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.TestStandards
                .Where(x => x.TestStandardId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — Raw Entity
        // ------------------------------------------------------------------ //

        public async Task<TestStandard?> GetByIdAsync(int id)
        {
            return await _context.TestStandards
                .Where(x => x.TestStandardId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(TestStandard entity)
        {
            try
            {
                _context.TestStandards.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating test standard: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating test standard: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(TestStandard entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.TestStandards.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting test standard: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting test standard: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static TestStandardResponseDto MapToDto(TestStandard entity) =>
            new TestStandardResponseDto
            {
                TestStandardId   = entity.TestStandardId,
                TestStandardName = entity.TestStandardName,
                IsActive         = entity.IsActive
            };
    }
}
