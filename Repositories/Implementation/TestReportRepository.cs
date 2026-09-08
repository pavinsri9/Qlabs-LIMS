using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.Enums;
using Testing_Module.Models.Entity;
using Testing_Module.Repositories.Interface;

namespace Testing_Module.Repositories.Implementation
{
    public class TestReportRepository : ITestReportRepository
    {
        private readonly AppDbContext _context;

        public TestReportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TestReport>> GetAllAsync(TestReportStatus? status = null, int? labLocationId = null)
        {
            var query = _context.TestReports
                .Include(r => r.TestRequest)
                .Include(r => r.LabLocation)
                .Include(r => r.TestMethod)
                    .ThenInclude(tm => tm!.TestStandard)
                .Where(r => !r.IsDelete)
                .AsNoTracking();

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            if (labLocationId.HasValue)
            {
                query = query.Where(r => r.LabLocationId == labLocationId.Value);
            }

            return await query.OrderByDescending(r => r.UpdateDate ?? r.CreatedDate).ToListAsync();
        }

        public async Task<TestReport?> GetByIdAsync(int reportId)
        {
            return await _context.TestReports
                .FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
        }

        public async Task<TestReport?> GetByIdWithDetailsAsync(int reportId)
        {
            return await _context.TestReports
                .Include(r => r.LabLocation)
                .Include(r => r.TestMethod)
                    .ThenInclude(tm => tm!.TestStandard)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Applicant)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.SampleType)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.TestStandard)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Level)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.WashCares)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Columns)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Rows)
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Columns.OrderBy(c => c.Sequence))
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Rows.OrderBy(row => row.Sequence))
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Cells)
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.TestMethod)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
        }

        public async Task<TestReport?> GetByBarcodeWithDetailsAsync(string barCode)
        {
            return await GetByBarcodeOrRequestIdWithDetailsAsync(barCode, null);
        }

        public async Task<TestReport?> GetByBarcodeOrRequestIdWithDetailsAsync(string? barCode, int? testRequestId)
        {
            var query = _context.TestReports
                .Include(r => r.LabLocation)
                .Include(r => r.TestMethod)
                    .ThenInclude(tm => tm!.TestStandard)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Applicant)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.SampleType)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.TestStandard)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Level)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.WashCares)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Columns)
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr!.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Rows)
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Columns.OrderBy(c => c.Sequence))
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Rows.OrderBy(row => row.Sequence))
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.Cells)
                .Include(r => r.Sections.OrderBy(s => s.DisplayOrder))
                    .ThenInclude(s => s.TestMethod)
                .Where(r => !r.IsDelete)
                .AsNoTracking();

            if (testRequestId.HasValue && testRequestId.Value > 0)
            {
                return await query.FirstOrDefaultAsync(r => r.TestRequestId == testRequestId.Value);
            }

            if (!string.IsNullOrWhiteSpace(barCode))
            {
                return await query.FirstOrDefaultAsync(r => r.BarCode == barCode || (r.TestRequest != null && r.TestRequest.BarCode == barCode));
            }

            return null;
        }

        public async Task<Result<TestReport>> CreateAsync(TestReport report)
        {
            _context.TestReports.Add(report);
            await _context.SaveChangesAsync();
            return Result.Ok(report);
        }

        public async Task<Result> UpdateAsync(TestReport report)
        {
            _context.TestReports.Update(report);
            await _context.SaveChangesAsync();
            return Result.Ok();
        }

        public async Task<Result> DeleteAsync(int reportId, int userBioId)
        {
            var report = await _context.TestReports.FindAsync(reportId);
            if (report == null || report.IsDelete)
            {
                return Result.Fail($"Test report with ID {reportId} was not found.");
            }

            report.IsDelete = true;
            report.UpdatedBy = userBioId;
            report.UpdateDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Result.Ok();
        }

        public async Task<Result> SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
            return Result.Ok();
        }
    }
}
