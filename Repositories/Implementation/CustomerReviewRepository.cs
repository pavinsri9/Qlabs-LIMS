using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;

namespace Qlabs.Repositories.Implementation
{
    public class CustomerReviewRepository : ICustomerReviewRepository
    {
        private readonly AppDbContext _context;

        public CustomerReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<CustomerReview>> CreateAsync(CustomerReview entity)
        {
            try
            {
                _context.CustomerReviews.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<CustomerReview>(
                    $"Database error while creating customer review: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<CustomerReview>(
                    $"Unexpected error while creating customer review: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<CustomerReviewResponseDto>> GetAllAsync()
        {
            var records = await _context.CustomerReviews
                .Where(x => !x.IsDelete)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<CustomerReviewResponseDto>> GetDropdownAsync()
        {
            var records = await _context.CustomerReviews
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.Review)
                .AsNoTracking()
                .ToListAsync();

            return records.Select(MapToDto).ToList();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — DTO (for read endpoints)
        // ------------------------------------------------------------------ //

        public async Task<CustomerReviewResponseDto?> GetByIdDtoAsync(int id)
        {
            var entity = await _context.CustomerReviews
                .Where(x => x.CustomerReviewId == id && !x.IsDelete)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return entity == null ? null : MapToDto(entity);
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID — raw entity (for Update / SoftDelete)
        // ------------------------------------------------------------------ //

        public async Task<CustomerReview?> GetByIdAsync(int id)
        {
            return await _context.CustomerReviews
                .Where(x => x.CustomerReviewId == id && !x.IsDelete)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(CustomerReview entity)
        {
            try
            {
                _context.CustomerReviews.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating customer review: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating customer review: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(CustomerReview entity)
        {
            try
            {
                entity.IsDelete   = true;
                entity.UpdateDate = DateTime.UtcNow;

                _context.CustomerReviews.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while deleting customer review: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while deleting customer review: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static CustomerReviewResponseDto MapToDto(CustomerReview entity) =>
            new CustomerReviewResponseDto
            {
                CustomerReviewId = entity.CustomerReviewId,
                Review           = entity.Review,
                IsActive         = entity.IsActive
            };
    }
}
