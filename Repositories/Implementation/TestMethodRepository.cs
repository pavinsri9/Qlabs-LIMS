using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestMethodDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class TestMethodRepository : ITestMethodRepository
    {
        private readonly AppDbContext _context;

        public TestMethodRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<TestMethod>> CreateAsync(TestMethod entity)
        {
            try
            {
                _context.TestMethods.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<TestMethod>(
                    $"Database error while creating test method: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestMethod>(
                    $"Unexpected error while creating test method: {ex.Message}");
            }
        }

        public async Task<IEnumerable<TestMethodResponseDto>> GetAllAsync(int? testStandardId = null)
        {
            var query = _context.TestMethods
                .Include(x => x.TestStandard)
                .Where(x => !x.IsDelete)
                .AsNoTracking();

            if (testStandardId.HasValue && testStandardId.Value > 0)
            {
                query = query.Where(x => x.TestStandardId == testStandardId.Value);
            }

            var records = await query.ToListAsync();
            return records.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<TestMethodResponseDto>> GetDropdownAsync(int? testStandardId = null)
        {
            var query = _context.TestMethods
                .Include(x => x.TestStandard)
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.TestMethodName)
                .AsNoTracking();

            if (testStandardId.HasValue && testStandardId.Value > 0)
            {
                query = query.Where(x => x.TestStandardId == testStandardId.Value);
            }

            var records = await query.ToListAsync();
            return records.Select(MapToDto).ToList();
        }

        public async Task<TestMethodResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.TestMethods
                .Include(x => x.TestStandard)
                .Where(x => x.TestMethodId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        public async Task<TestMethod?> GetByIdAsync(int id)
        {
            return await _context.TestMethods
                .Include(x => x.TestStandard)
                .Where(x => x.TestMethodId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        public async Task<Result> UpdateAsync(TestMethod entity)
        {
            try
            {
                _context.TestMethods.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating test method: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating test method: {ex.Message}");
            }
        }

        public async Task<Result> SoftDeleteAsync(TestMethod entity)
        {
            try
            {
                entity.IsDelete = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.TestMethods.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting test method: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting test method: {ex.Message}");
            }
        }

        private static TestMethodResponseDto MapToDto(TestMethod entity) =>
            new TestMethodResponseDto
            {
                TestMethodId     = entity.TestMethodId,
                TestStandardId   = entity.TestStandardId,
                TestStandardName = entity.TestStandard?.TestStandardName,
                TestMethodName   = entity.TestMethodName,
                Description      = entity.Description,
                IsActive         = entity.IsActive
            };
    }
}
