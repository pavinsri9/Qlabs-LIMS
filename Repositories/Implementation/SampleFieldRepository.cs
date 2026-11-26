using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class SampleFieldRepository : ISampleFieldRepository
    {
        private readonly AppDbContext _context;

        public SampleFieldRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SampleFieldMaster>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.SampleFieldMasters
                .Include(sf => sf.CategoryMappings.Where(cm => !cm.IsDelete))
                    .ThenInclude(cm => cm.Category)
                .Where(sf => !sf.IsDelete);

            if (!includeInactive)
            {
                query = query.Where(sf => sf.IsActive);
            }

            return await query.OrderBy(sf => sf.FieldName).AsNoTracking().ToListAsync();
        }

        public async Task<SampleFieldMaster?> GetByIdWithCategoriesAsync(int id)
        {
            return await _context.SampleFieldMasters
                .Include(sf => sf.CategoryMappings.Where(cm => !cm.IsDelete))
                    .ThenInclude(cm => cm.Category)
                .FirstOrDefaultAsync(sf => sf.Id == id && !sf.IsDelete);
        }

        public async Task<IEnumerable<SampleFieldMaster>> GetFieldsByCategoryIdAsync(int categoryId)
        {
            return await _context.SampleFieldMasters
                .Include(sf => sf.CategoryMappings.Where(cm => !cm.IsDelete))
                    .ThenInclude(cm => cm.Category)
                .Where(sf => !sf.IsDelete && sf.IsActive && sf.CategoryMappings.Any(cm => !cm.IsDelete && cm.CategoryId == categoryId))
                .OrderBy(sf => sf.FieldName)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(string fieldName, int? excludeId = null)
        {
            var trimmed = fieldName.Trim().ToLower();
            var query = _context.SampleFieldMasters.Where(sf => !sf.IsDelete && sf.FieldName.ToLower() == trimmed);
            if (excludeId.HasValue)
            {
                query = query.Where(sf => sf.Id != excludeId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task<Result<SampleFieldMaster>> CreateAsync(SampleFieldMaster field, List<int>? categoryIds, int userBioId)
        {
            field.CreatedBy = userBioId;
            field.CreatedDate = DateTime.UtcNow;

            await _context.SampleFieldMasters.AddAsync(field);
            await _context.SaveChangesAsync();

            if (categoryIds != null && categoryIds.Any())
            {
                var distinctCatIds = categoryIds.Distinct().ToList();
                foreach (var catId in distinctCatIds)
                {
                    _context.SampleFieldCategoryMappings.Add(new SampleFieldCategoryMapping
                    {
                        SampleFieldId = field.Id,
                        CategoryId = catId,
                        CreatedBy = userBioId,
                        CreatedDate = DateTime.UtcNow
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Result.Ok(field);
        }

        public async Task<Result> UpdateAsync(SampleFieldMaster field, List<int>? categoryIds, int userBioId)
        {
            var existing = await _context.SampleFieldMasters
                .Include(sf => sf.CategoryMappings)
                .FirstOrDefaultAsync(sf => sf.Id == field.Id && !sf.IsDelete);

            if (existing == null)
            {
                return Result.Fail($"Sample field with ID {field.Id} was not found.");
            }

            existing.FieldName = field.FieldName;
            existing.Type = field.Type;
            existing.ApiFieldKey = field.Type == Models.Enums.SampleFieldType.ApiField ? field.ApiFieldKey : null;
            existing.IsActive = field.IsActive;
            existing.IsEditable = field.IsEditable;
            existing.UpdatedBy = userBioId;
            existing.UpdateDate = DateTime.UtcNow;

            // Sync category mappings
            var currentMappings = existing.CategoryMappings.Where(cm => !cm.IsDelete).ToList();
            var newCatIds = categoryIds?.Distinct().ToList() ?? new List<int>();

            // Remove unselected
            foreach (var mapping in currentMappings)
            {
                if (!newCatIds.Contains(mapping.CategoryId))
                {
                    mapping.IsDelete = true;
                    mapping.UpdatedBy = userBioId;
                    mapping.UpdateDate = DateTime.UtcNow;
                }
            }

            // Add new
            var existingCatIds = currentMappings.Where(cm => !cm.IsDelete).Select(cm => cm.CategoryId).ToList();
            foreach (var catId in newCatIds)
            {
                if (!existingCatIds.Contains(catId))
                {
                    var previouslyDeleted = existing.CategoryMappings.FirstOrDefault(cm => cm.CategoryId == catId && cm.IsDelete);
                    if (previouslyDeleted != null)
                    {
                        previouslyDeleted.IsDelete = false;
                        previouslyDeleted.UpdatedBy = userBioId;
                        previouslyDeleted.UpdateDate = DateTime.UtcNow;
                    }
                    else
                    {
                        _context.SampleFieldCategoryMappings.Add(new SampleFieldCategoryMapping
                        {
                            SampleFieldId = existing.Id,
                            CategoryId = catId,
                            CreatedBy = userBioId,
                            CreatedDate = DateTime.UtcNow
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Result.Ok();
        }

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            var existing = await _context.SampleFieldMasters
                .Include(sf => sf.CategoryMappings)
                .FirstOrDefaultAsync(sf => sf.Id == id && !sf.IsDelete);

            if (existing == null)
            {
                return Result.Fail($"Sample field with ID {id} was not found.");
            }

            existing.IsDelete = true;
            existing.UpdatedBy = userBioId;
            existing.UpdateDate = DateTime.UtcNow;

            foreach (var cm in existing.CategoryMappings)
            {
                cm.IsDelete = true;
                cm.UpdatedBy = userBioId;
                cm.UpdateDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Result.Ok();
        }

        public async Task<Result> ToggleStatusAsync(int id, bool? isActive, int userBioId)
        {
            var existing = await _context.SampleFieldMasters
                .FirstOrDefaultAsync(sf => sf.Id == id && !sf.IsDelete);

            if (existing == null)
            {
                return Result.Fail($"Sample field with ID {id} was not found.");
            }

            existing.IsActive = isActive ?? !existing.IsActive;
            existing.UpdatedBy = userBioId;
            existing.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Result.Ok();
        }
    }
}

