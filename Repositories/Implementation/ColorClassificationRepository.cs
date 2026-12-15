using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.ColorClassificationDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class ColorClassificationRepository : IColorClassificationRepository
    {
        private readonly AppDbContext _context;

        public ColorClassificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<ColorClassification>> CreateAsync(ColorClassification entity)
        {
            try
            {
                _context.ColorClassifications.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<ColorClassification>(
                    $"Database error while creating color classification: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorClassification>(
                    $"Unexpected error while creating color classification: {ex.Message}");
            }
        }

        public async Task<IEnumerable<ColorClassificationResponseDto>> GetAllAsync()
        {
            var records = await _context.ColorClassifications
                .Where(x => !x.IsDelete)
                .OrderByDescending(x => x.Id)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<ColorClassificationResponseDto>> GetDropdownAsync()
        {
            var records = await _context.ColorClassifications
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.ClassificationName)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        public async Task<ColorClassificationResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.ColorClassifications
                .Where(x => x.Id == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        public async Task<ColorClassification?> GetByIdAsync(int id)
        {
            return await _context.ColorClassifications
                .Where(x => x.Id == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsByNameAsync(string classificationName, int? excludeId = null)
        {
            var normalized = classificationName.Trim().ToLower();
            return await _context.ColorClassifications
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete
                            && x.ClassificationName.ToLower() == normalized
                            && (!excludeId.HasValue || x.Id != excludeId.Value));
        }

        public async Task<bool> IsReferencedInTestRequestsAsync(int id)
        {
            return await _context.TestRequests
                .AsNoTracking()
                .AnyAsync(tr => !tr.IsDelete && tr.ColorClassificationId == id);
        }

        public async Task<Result> UpdateAsync(ColorClassification entity)
        {
            try
            {
                _context.ColorClassifications.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating color classification: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating color classification: {ex.Message}");
            }
        }

        public async Task<Result> SoftDeleteAsync(ColorClassification entity)
        {
            try
            {
                entity.IsDelete = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.ColorClassifications.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting color classification: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting color classification: {ex.Message}");
            }
        }

        private static ColorClassificationResponseDto MapToDto(ColorClassification entity) =>
            new ColorClassificationResponseDto
            {
                Id = entity.Id,
                ClassificationName = entity.ClassificationName,
                IsActive = entity.IsActive
            };
    }
}
