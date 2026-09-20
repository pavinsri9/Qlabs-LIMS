using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.FeatureDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class FeatureRepository : IFeatureRepository
    {
        private readonly AppDbContext _context;

        public FeatureRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Feature>> AddAsync(Feature feature)
        {
            try
            {
                _context.Features.Add(feature);
                await _context.SaveChangesAsync();
                return Result.Ok(feature);
            }
            catch (Exception ex)
            {
                return Result.Fail<Feature>($"Database error adding feature: {ex.Message}");
            }
        }

        public async Task<Feature?> GetByIdAsync(int id)
        {
            return await _context.Features
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDelete);
        }

        public async Task<Feature?> GetByCodeAsync(string code)
        {
            var normalizedCode = code.Trim().ToUpperInvariant();
            return await _context.Features
                .FirstOrDefaultAsync(f => f.Code == normalizedCode && !f.IsDelete);
        }

        public async Task<IEnumerable<Feature>> GetAllAsync(FeatureFilterDto? filter = null)
        {
            var query = _context.Features
                .AsNoTracking()
                .Where(f => !f.IsDelete);

            if (filter != null)
            {
                if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                {
                    var term = filter.SearchTerm.Trim().ToLower();
                    query = query.Where(f => f.Name.ToLower().Contains(term) || f.Code.ToLower().Contains(term));
                }

                if (filter.IsMenu.HasValue)
                {
                    query = query.Where(f => f.IsMenu == filter.IsMenu.Value);
                }

                if (filter.IsActive.HasValue)
                {
                    query = query.Where(f => f.IsActive == filter.IsActive.Value);
                }
            }

            return await query
                .OrderBy(f => f.DisplayOrder)
                .ThenBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<List<Feature>> GetAllActiveAsync()
        {
            return await _context.Features
                .AsNoTracking()
                .Where(f => !f.IsDelete && f.IsActive)
                .OrderBy(f => f.DisplayOrder)
                .ThenBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<List<Feature>> GetAllActiveWithPermissionTypesAsync()
        {
            return await _context.Features
                .AsNoTracking()
                .Include(f => f.FeaturePermissionTypes.Where(fpt => !fpt.IsDelete))
                    .ThenInclude(fpt => fpt.PermissionType)
                .Where(f => !f.IsDelete && f.IsActive)
                .OrderBy(f => f.DisplayOrder)
                .ThenBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<bool> HasChildrenAsync(int id)
        {
            return await _context.Features
                .AnyAsync(f => f.ParentFeatureId == id && !f.IsDelete);
        }

        public async Task<bool> ExistsCodeAsync(string code, int? excludeId = null)
        {
            var normalizedCode = code.Trim().ToUpperInvariant();
            var query = _context.Features
                .Where(f => f.Code == normalizedCode && !f.IsDelete);

            if (excludeId.HasValue)
            {
                query = query.Where(f => f.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Result> UpdateAsync(Feature feature)
        {
            try
            {
                _context.Features.Update(feature);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Database error updating feature: {ex.Message}");
            }
        }
    }
}
