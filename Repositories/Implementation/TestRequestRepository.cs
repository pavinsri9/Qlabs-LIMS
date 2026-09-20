using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestRequestDto;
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

        public async Task<IEnumerable<TestRequest>> GetAllAsync()
        {
            return await _context.TestRequests
                .Where(x => !x.IsDelete)
                .Include(x => x.Applicant)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.Level)
                .Include(x => x.WashCares)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .Include(x => x.ColorFastnesses)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<TestRequest?> GetByIdAsync(int id)
        {
            return await _context.TestRequests
                .Where(x => x.TestRequestId == id && !x.IsDelete)
                .Include(x => x.Applicant)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.Level)
                .Include(x => x.WashCares)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .Include(x => x.ColorFastnesses)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync();
        }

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

        public async Task<string?> GetLastTestReportNoAsync()
        {
            return await _context.TestRequests
                .Where(tr => !string.IsNullOrEmpty(tr.TestReportNo))
                .OrderByDescending(tr => tr.TestRequestId)
                .Select(tr => tr.TestReportNo)
                .FirstOrDefaultAsync();
        }

        public async Task<List<TestReportNumberLookupDto>> GetAllTestReportNumbersAsync()
        {
            var existingReportRequestIds = _context.TestReports
                .Where(r => !r.IsDelete)
                .Select(r => r.TestRequestId);

            var existingReportBarcodes = _context.TestReports
                .Where(r => !r.IsDelete && !string.IsNullOrEmpty(r.BarCode))
                .Select(r => r.BarCode);

            return await _context.TestRequests
                .Where(tr => !tr.IsDelete 
                          && !string.IsNullOrEmpty(tr.TestReportNo)
                          && !existingReportRequestIds.Contains(tr.TestRequestId)
                          && !existingReportBarcodes.Contains(tr.BarCode))
                .OrderByDescending(tr => tr.TestRequestId)
                .Select(tr => new TestReportNumberLookupDto(tr.TestRequestId, tr.TestReportNo))
                .Distinct()
                .ToListAsync();
        }
    }
}