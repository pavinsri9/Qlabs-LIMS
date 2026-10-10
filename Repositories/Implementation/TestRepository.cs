using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class TestRepository : ITestRepository
    {
        private readonly AppDbContext _context;
 
        public TestRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<Test>> CreateAsync(Test entity)
        {
            try
            {
                _context.Tests.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Test>(
                    $"Database error while creating test: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Test>(
                    $"Unexpected error while creating test: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<TestResponseDto>> GetAllAsync()
        {
            var records = await _context.Tests
                .Where(x => !x.IsDelete)
                .Include(x => x.ReportTemplate)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<TestResponseDto>> GetDropdownAsync()
        {
            var records = await _context.Tests
                .Where(x => !x.IsDelete && x.IsActive)
                .Include(x => x.ReportTemplate)
                .OrderBy(x => x.TestName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //

        public async Task<TestResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.Tests
                .Where(x => x.Id == id && !x.IsDelete)
                .Include(x => x.ReportTemplate)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //

        public async Task<Test?> GetByIdAsync(int id)
        {
            return await _context.Tests
                .Where(x => x.Id == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(Test entity)
        {
            try
            {
                _context.Tests.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating test: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating test: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(Test entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.Tests.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting test: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting test: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  REPORT TEMPLATE EXISTENCE CHECK
        // ------------------------------------------------------------------ //

        public async Task<bool> ReportTemplateExistsAsync(int reportTemplateId)
        {
            return await _context.ReportTemplates
                .AnyAsync(t => t.Id == reportTemplateId && !t.IsDelete);
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static TestResponseDto MapToDto(Test entity) =>
            new TestResponseDto
            {
                Id                 = entity.Id,
                TestName           = entity.TestName,
                Remarks            = entity.Remarks,
                ReportTemplateId   = entity.ReportTemplateId,
                ReportTemplateName = entity.ReportTemplate?.Name,
                CategoryId         = (int?)entity.CategoryId,
                CategoryName       = entity.CategoryId switch
                {
                    TestCategory.PhysicalTest => "Physical Test",
                    TestCategory.ColourFastnessTest => "Colour fastness Test",
                    _ => null
                },
                IsActive           = entity.IsActive
            };
    }
}
