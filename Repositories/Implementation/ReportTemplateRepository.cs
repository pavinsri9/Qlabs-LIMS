using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Testing_Module.Models.Entity;
using Testing_Module.Repositories.Interface;

namespace Testing_Module.Repositories.Implementation;

public class ReportTemplateRepository : IReportTemplateRepository
{
    private readonly AppDbContext _context;

    public ReportTemplateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReportTemplate>> GetAllAsync(bool? isActive = null)
    {
        var query = _context.ReportTemplates.AsNoTracking();
        if (isActive.HasValue)
        {
            query = query.Where(t => t.IsActive == isActive.Value);
        }
        return await query.OrderByDescending(t => t.UpdateDate ?? t.CreatedDate).ToListAsync();
    }

    public async Task<ReportTemplate?> GetByIdAsync(int id)
    {
        return await _context.ReportTemplates.FindAsync(id);
    }

    public async Task<ReportTemplate?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.ReportTemplates
            .Include(t => t.Columns.OrderBy(c => c.Sequence))
            .Include(t => t.Rows.OrderBy(r => r.Sequence))
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        var query = _context.ReportTemplates.Where(t => t.Name.ToLower() == name.ToLower() && t.IsActive);
        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    public async Task<Result<ReportTemplate>> CreateAsync(ReportTemplate template)
    {
        _context.ReportTemplates.Add(template);
        await _context.SaveChangesAsync();
        return Result.Ok(template);
    }

    public async Task<Result> UpdateAsync(ReportTemplate template)
    {
        _context.ReportTemplates.Update(template);
        await _context.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var template = await _context.ReportTemplates.FindAsync(id);
        if (template == null)
        {
            return Result.Fail($"Report template with ID {id} was not found.");
        }

        template.IsDelete = true;
        template.IsActive = false;
        template.UpdateDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result> SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
        return Result.Ok();
    }
}
