using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.Enums;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Entity;
using Testing_Module.Repositories.Interface;

namespace Testing_Module.Repositories.Implementation
{
    public class SampleDetailsRepository : ISampleDetailsRepository
    {
        private readonly AppDbContext _context;

        public SampleDetailsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SampleDetails>> GetByReportIdAsync(int reportId)
        {
            return await _context.SampleDetails
                .Include(sd => sd.SampleField)
                .Where(sd => sd.TestReportId == reportId && !sd.IsDelete)
                .OrderBy(sd => sd.DisplayOrder)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Result<List<SampleDetailItemDto>>> BulkSaveAsync(int reportId, List<SaveSampleDetailItemDto> items, int userBioId)
        {
            var report = await _context.TestReports
                .FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);

            if (report == null)
            {
                return Result.Fail<List<SampleDetailItemDto>>($"Test report with ID {reportId} was not found.");
            }

            if (report.Status == TestReportStatus.Approved)
            {
                return Result.Fail<List<SampleDetailItemDto>>("Sample details cannot be modified on an approved test report.");
            }

            // Prevent duplicate SampleFieldId within the submission
            var duplicateFieldIds = items
                .GroupBy(i => i.SampleFieldId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateFieldIds.Any())
            {
                return Result.Fail<List<SampleDetailItemDto>>($"Duplicate sample fields detected in the request: {string.Join(", ", duplicateFieldIds)}.");
            }

            // Retrieve all existing records (including soft-deleted to reactivate if needed)
            var existingDetails = await _context.SampleDetails
                .IgnoreQueryFilters()
                .Where(sd => sd.TestReportId == reportId)
                .ToListAsync();

            var activeDetails = existingDetails.Where(sd => !sd.IsDelete).ToList();
            var incomingFieldIds = items.Select(i => i.SampleFieldId).ToHashSet();

            // 1. Soft-delete items that are no longer in the incoming list
            foreach (var active in activeDetails)
            {
                if (!incomingFieldIds.Contains(active.SampleFieldId))
                {
                    active.IsDelete = true;
                    active.UpdatedBy = userBioId;
                    active.UpdateDate = DateTime.UtcNow;
                }
            }

            // 2. Upsert incoming items
            foreach (var item in items)
            {
                var match = existingDetails.FirstOrDefault(sd => sd.SampleFieldId == item.SampleFieldId);

                if (match != null)
                {
                    match.Value = item.Value;
                    match.DisplayOrder = item.DisplayOrder;
                    match.IsDelete = false;
                    match.UpdatedBy = userBioId;
                    match.UpdateDate = DateTime.UtcNow;
                }
                else
                {
                    var newRecord = new SampleDetails
                    {
                        TestReportId = reportId,
                        SampleFieldId = item.SampleFieldId,
                        Value = item.Value,
                        DisplayOrder = item.DisplayOrder,
                        IsDelete = false,
                        CreatedBy = userBioId,
                        CreatedDate = DateTime.UtcNow
                    };
                    await _context.SampleDetails.AddAsync(newRecord);
                }
            }

            report.UpdatedBy = userBioId;
            report.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Return fresh list with navigation details
            var freshDetails = await _context.SampleDetails
                .Include(sd => sd.SampleField)
                .Where(sd => sd.TestReportId == reportId && !sd.IsDelete)
                .OrderBy(sd => sd.DisplayOrder)
                .AsNoTracking()
                .Select(sd => new SampleDetailItemDto(
                    sd.Id,
                    sd.SampleFieldId,
                    sd.SampleField != null ? sd.SampleField.FieldName : string.Empty,
                    sd.SampleField != null ? (int)sd.SampleField.Type : 2,
                    sd.SampleField != null ? sd.SampleField.ApiFieldKey : null,
                    sd.Value,
                    sd.DisplayOrder,
                    sd.SampleField != null ? sd.SampleField.IsEditable : true
                ))
                .ToListAsync();

            return Result.Ok(freshDetails);
        }

        public async Task<Result> DeleteAsync(int reportId, int sampleDetailId, int userBioId)
        {
            var detail = await _context.SampleDetails
                .Include(sd => sd.TestReport)
                .FirstOrDefaultAsync(sd => sd.Id == sampleDetailId && sd.TestReportId == reportId && !sd.IsDelete);

            if (detail == null)
            {
                return Result.Fail($"Sample detail with ID {sampleDetailId} was not found on this report.");
            }

            if (detail.TestReport != null && detail.TestReport.Status == TestReportStatus.Approved)
            {
                return Result.Fail("Cannot delete sample details on an approved test report.");
            }

            detail.IsDelete = true;
            detail.UpdatedBy = userBioId;
            detail.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Result.Ok();
        }
    }
}

