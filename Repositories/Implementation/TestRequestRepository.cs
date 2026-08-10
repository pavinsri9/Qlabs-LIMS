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
    public class TestRequestRepository : ITestRequestRepository
    {
        private readonly AppDbContext _context;

        public TestRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequest>> CreateAsync(TestRequest entity)
        {
            try
            {
                _context.TestRequests.Add(entity);
                await _context.SaveChangesAsync();
                return Result.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<TestRequest>(
                    $"Database error while creating test request: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequest>(
                    $"Unexpected error while creating test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<TestRequest>> GetAllAsync()
        {
            return await _context.TestRequests
                .Where(x => !x.IsDelete)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.WashCares)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .AsNoTracking()
                .ToListAsync();
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<TestRequest?> GetByIdAsync(int id)
        {
            return await _context.TestRequests
                .Where(x => x.TestRequestId == id && !x.IsDelete)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.WashCares)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .FirstOrDefaultAsync();
        }

        // ------------------------------------------------------------------ //
        //  UPDATE (Used for both updates and soft-delete)
        // ------------------------------------------------------------------ //

        public async Task<Result> UpdateAsync(TestRequest entity)
        {
            try
            {
                _context.TestRequests.Update(entity);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail(
                    $"Database error while updating test request: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    $"Unexpected error while updating test request: {ex.Message}");
            }
        }

        public async Task<string?> GetLastBarCodeAsync()
        {
            return await _context.TestRequests
                .OrderByDescending(tr => tr.TestRequestId)
                .Select(tr => tr.BarCode)
                .FirstOrDefaultAsync();
        }
    }
}
