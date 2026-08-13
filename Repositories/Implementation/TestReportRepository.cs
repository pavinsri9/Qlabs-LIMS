using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Testing_Module.Models.Entity;
using Testing_Module.Models.Enums;
using Testing_Module.Repositories.Interface;

namespace Testing_Module.Repositories.Implementation;

public class TestReportRepository : ITestReportRepository
{
    private readonly AppDbContext _context;

    public TestReportRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TestReport>> GetAllAsync(int? templateId = null, ReportStatus? status = null)
    {
        var query = _context.TestReports.AsNoTracking();

        if (templateId.HasValue)
        {
            query = query.Where(r => r.TemplateId == templateId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        return await query.OrderByDescending(r => r.UpdateDate ?? r.CreatedDate).ToListAsync();
    }

    public async Task<TestReport?> GetByIdAsync(int reportId)
    {
        return await _context.TestReports.FindAsync(reportId);
    }

    public async Task<TestReport?> GetByIdWithDetailsAsync(int reportId)
    {
        return await _context.TestReports
            .Include(r => r.Columns.OrderBy(c => c.Sequence))
            .Include(r => r.Rows.OrderBy(row => row.Sequence))
            .Include(r => r.Cells)
            .FirstOrDefaultAsync(r => r.Id == reportId);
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

    public async Task<Result> DeleteAsync(int reportId)
    {
        var report = await _context.TestReports.FindAsync(reportId);
        if (report == null)
        {
            return Result.Fail($"Test report with ID {reportId} was not found.");
        }

        report.IsDelete = true;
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
