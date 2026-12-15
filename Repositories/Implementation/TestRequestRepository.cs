using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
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
        //  GET ALL (optimized: DB-only, no HTTP calls)
        // ------------------------------------------------------------------ //

        public async Task<IEnumerable<TestRequestSummaryDto>> GetAllSummaryAsync()
        {
            // 1. Collect approved test request IDs in a single fast query
            var approvedRequestIds = await _context.TestReports
                .Where(r => !r.IsDelete && r.Status == TestReportStatus.Approved)
                .Select(r => r.TestRequestId)
                .ToListAsync();

            var approvedSet = approvedRequestIds.ToHashSet();

            // 2. Project only required columns — no heavy navigation loads
            return await _context.TestRequests
                .Where(x => !x.IsDelete)
                .OrderByDescending(x => x.TestRequestId)
                .Select(x => new TestRequestSummaryDto
                {
                    TestRequestId    = x.TestRequestId,
                    Status           = x.Status,
                    BarCode          = x.BarCode,
                    TestReportNo     = x.TestReportNo,

                    SampleTypeId     = x.SampleTypeId,
                    SampleTypeName   = x.SampleType != null ? x.SampleType.SampleName : null,

                    TestStandardId   = x.TestStandardId,
                    TestStandardName = x.TestStandard != null ? x.TestStandard.TestStandardName : null,

                    TestStageId      = x.TestStageId,
                    TestStageName    = x.TestStage != null ? x.TestStage.Name : null,

                    LevelId          = x.LevelId,
                    LevelName        = x.Level != null ? x.Level.LevelName : null,

                    ApplicantBioId   = x.ApplicantBioId,
                    UserBioId        = x.ApplicantBioId,
                    DivisionId       = x.DivisionId,
                    DivisionHeadName = x.Division != null ? x.Division.Name : null,
                    DivisionCategory = x.Division != null ? x.Division.Category.ToString() : null,
                    ContactPersonName = x.ContactPersonName,
                    ConcernId        = x.ConcernId,
                    ConcernAddressId = x.ConcernAddressId,
                    FmName           = x.FmName,
                    ContactNumber    = x.ContactNumber,

                    JobId            = x.JobId,
                    JobNoId          = x.JobNoId,
                    FabricId         = x.FabricId,
                    JobNo            = x.JobNo,
                    EndUse           = x.EndUse,
                    Destination      = x.Destination,
                    PrintTypeId      = x.PrintTypeId,
                    PrintTypeName    = x.PrintTypeNav != null ? x.PrintTypeNav.PrintTyp : null,
                    ColorClassificationId = x.ColorClassificationId,
                    ColorClassificationName = x.ColorClassification != null ? x.ColorClassification.ClassificationName : null,
                    SampleColor      = x.SampleColor,

                    NumberOfWashes   = x.NumberOfWashes,
                    WashLaunderingTemperature = x.WashLaunderingTemperature,
                    FusingTemperature = x.FusingTemperature,
                    FusingDuration   = x.FusingDuration,
                    FusingPressure   = x.FusingPressure,
                    FusingMachineNo  = x.FusingMachineNo,

                    ServiceTime      = x.ServiceTime,
                    RequireDate      = x.RequireDate,
                    RequireTime      = x.RequireTime,
                    IsSampleReturn   = x.IsSampleReturn,
                    ReceivedUserBioId = x.ReceivedUserBioId,
                    ReceivedDate     = x.ReceivedDate,
                    ReferenceTestRequestId = x.ReferenceTestRequestId,
                    ReferenceTestReportNo  = x.ReferenceTestRequest != null ? x.ReferenceTestRequest.TestReportNo : null,

                    IsReportApproved = approvedSet.Contains(x.TestRequestId)
                })
                .AsNoTracking()
                .ToListAsync();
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
                .Include(x => x.Division)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.TestStage)
                .Include(x => x.Level)
                .Include(x => x.PrintTypeNav)
                .Include(x => x.ColorClassification)
                .Include(x => x.WashCares)
                .Include(x => x.WashCareImages)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<TestRequest?> GetByIdAsync(int id, bool asNoTracking = false)
        {
            var query = _context.TestRequests
                .Where(x => x.TestRequestId == id && !x.IsDelete)
                .Include(x => x.Division)
                .Include(x => x.SampleType)
                .Include(x => x.TestStandard)
                .Include(x => x.TestStage)
                .Include(x => x.Level)
                .Include(x => x.PrintTypeNav)
                .Include(x => x.ColorClassification)
                .Include(x => x.ReferenceTestRequest)
                .Include(x => x.WashCares)
                .Include(x => x.WashCareImages)
                .Include(x => x.Tests)
                .Include(x => x.CustomerReviews)
                .AsSplitQuery();

            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<Result> UpdateAsync(TestRequest entity)
        {
            try
            {
                if (_context.Entry(entity).State == EntityState.Detached)
                {
                    _context.TestRequests.Update(entity);
                }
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