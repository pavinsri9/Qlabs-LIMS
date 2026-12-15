using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Entity;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Interface;

namespace Testing_Module.Services.Implementation
{
    public class RevisionReportService : IRevisionReportService
    {
        private readonly ITestReportRepository _reportRepository;
        private readonly AppDbContext _context;
        private readonly IInternalAPIService _internalApiService;
        private readonly IUserService _userService;
        private readonly IReportService _reportService;

        public RevisionReportService(
            ITestReportRepository reportRepository,
            AppDbContext context,
            IInternalAPIService internalApiService,
            IUserService userService,
            IReportService reportService)
        {
            _reportRepository = reportRepository;
            _context = context;
            _internalApiService = internalApiService;
            _userService = userService;
            _reportService = reportService;
        }

        private async Task<string?> GetUserNameAndRoleAsync(int bioId)
        {
            if (bioId <= 0) return null;

            try
            {
                string? empName = null;
                var userResult = await _internalApiService.GetNameByBioIdAsync(bioId);
                if (userResult.IsSuccess && !string.IsNullOrWhiteSpace(userResult.Value?.EmpName))
                    empName = userResult.Value.EmpName;

                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserBioId == bioId && !u.IsDelete);

                string? roleName = null;
                if (user != null)
                {
                    var roleMapping = await _context.RoleMappings
                        .Include(rm => rm.role)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(rm => rm.UserId == user.UsersId && !rm.IsDelete);

                    roleName = roleMapping?.role?.RoleName;
                }

                if (!string.IsNullOrWhiteSpace(empName) && !string.IsNullOrWhiteSpace(roleName))
                    return $"{empName} - {roleName}";

                return empName ?? roleName ?? bioId.ToString();
            }
            catch
            {
                return bioId.ToString();
            }
        }

        // 1. GET ALL REVISIONS
        public async Task<Result<List<ReportSummaryDto>>> GetRevisionsAsync(int? status = null, int? labLocationId = null)
        {
            try
            {
                TestReportStatus? statusEnum = status.HasValue ? (TestReportStatus)status.Value : null;

                var reports = await _reportRepository.GetAllAsync(statusEnum, labLocationId, isRevision: true);

                var userBioIds = reports.Select(r => r.CreatedBy)
                    .Concat(reports.Where(r => r.CheckedBy.HasValue).Select(r => r.CheckedBy!.Value))
                    .Concat(reports.Where(r => r.ApprovedBy.HasValue).Select(r => r.ApprovedBy!.Value))
                    .Concat(reports.Where(r => r.RejectedBy.HasValue).Select(r => r.RejectedBy!.Value))
                    .Where(id => id > 0)
                    .Distinct()
                    .ToList();

                var bioIdToNameMap = new Dictionary<int, string>();
                foreach (var bioId in userBioIds)
                {
                    var display = await GetUserNameAndRoleAsync(bioId);
                    bioIdToNameMap[bioId] = display ?? bioId.ToString();
                }

                var list = reports.Select(r => {
                    var baseNo = r.TestRequest?.TestReportNo ?? string.Empty;
                    var displayNo = $"{baseNo}{r.RevisionSuffix ?? "A"}";
                    var origNo = r.OriginalReport?.TestRequest?.TestReportNo ?? baseNo;

                    return new ReportSummaryDto(
                        r.Id,
                        r.TestRequestId,
                        r.BarCode,
                        displayNo,
                        r.Status,
                        r.Status.ToString(),
                        r.LabLocationId,
                        r.LabLocation?.LabName,
                        r.TestMethodId,
                        r.TestMethod?.TestMethodName,
                        r.TestRequest?.Division?.Name,
                        r.TestRequest?.JobNo,
                        bioIdToNameMap.TryGetValue(r.CreatedBy, out var cName) ? cName : (r.CreatedBy > 0 ? r.CreatedBy.ToString() : null),
                        r.CheckedBy.HasValue && bioIdToNameMap.TryGetValue(r.CheckedBy.Value, out var chkName) ? chkName : r.CheckedBy?.ToString(),
                        r.CheckedDate,
                        r.ApprovedBy.HasValue && bioIdToNameMap.TryGetValue(r.ApprovedBy.Value, out var aName) ? aName : r.ApprovedBy?.ToString(),
                        r.ApprovedDate,
                        r.RejectedBy.HasValue && bioIdToNameMap.TryGetValue(r.RejectedBy.Value, out var rejName) ? rejName : r.RejectedBy?.ToString(),
                        r.RejectedDate,
                        r.CreatedDate,
                        r.UpdateDate,
                        r.TestRequest?.ServiceTime,
                        r.TestRequest != null ? (r.TestRequest.ServiceTime == 1 ? "express" : r.TestRequest.ServiceTime == 2 ? "emergency" : "regular") : "regular",
                        null,
                        true,
                        r.OriginalReportId,
                        origNo,
                        r.RevisionSuffix ?? "A"
                    );
                }).ToList();

                return Result.Ok(list);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ReportSummaryDto>>($"Error fetching revision reports: {ex.Message}");
            }
        }

        // 2. GET APPROVED REPORTS ELIGIBLE FOR REVISION (dropdown)
        public async Task<Result<List<EligibleOriginalReportDto>>> GetEligibleOriginalReportsAsync()
        {
            try
            {
                var eligibleReports = await _reportRepository.GetApprovedEligibleForRevisionAsync();

                var list = eligibleReports.Select(r => new EligibleOriginalReportDto(
                    r.Id,
                    r.TestRequestId,
                    r.BarCode,
                    r.TestRequest?.TestReportNo ?? string.Empty,
                    r.TestRequest?.JobNo,
                    null,
                    null,
                    r.ApprovedDate
                )).ToList();

                return Result.Ok(list);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<EligibleOriginalReportDto>>($"Error retrieving eligible reports: {ex.Message}");
            }
        }

        // 3. CREATE REVISION FROM APPROVED ORIGINAL REPORT
        public async Task<Result<TestReportDetailResponseDto>> CreateRevisionFromOriginalAsync(int originalReportId, int createdBioId)
        {
            try
            {
                // Fetch the full original report with all sections, columns, rows, and cells
                var originalReport = await _context.TestReports
                    .Include(r => r.TestRequest)
                    .Include(r => r.Sections)
                        .ThenInclude(s => s.Columns)
                    .Include(r => r.Sections)
                        .ThenInclude(s => s.Rows)
                    .Include(r => r.Sections)
                        .ThenInclude(s => s.Cells)
                    .FirstOrDefaultAsync(r => r.Id == originalReportId && !r.IsDelete);

                if (originalReport == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Original report with ID {originalReportId} not found.");

                if (originalReport.Status != TestReportStatus.Approved)
                    return Result.Fail<TestReportDetailResponseDto>("Only an APPROVED Test Report can be revised.");

                if (originalReport.IsRevision)
                    return Result.Fail<TestReportDetailResponseDto>("A revision report cannot be revised again. Only an original report can have a revision.");

                // Check condition: Original record has only one revision
                bool alreadyHasRevision = await _context.TestReports
                    .AnyAsync(r => r.OriginalReportId == originalReportId && !r.IsDelete);

                if (alreadyHasRevision)
                    return Result.Fail<TestReportDetailResponseDto>("This original test report already has a revision created. An original report can have only one revision.");

                // Create new Revision TestReport
                var revisionReport = new TestReport
                {
                    TestRequestId = originalReport.TestRequestId,
                    BarCode = originalReport.BarCode,
                    LabLocationId = originalReport.LabLocationId,
                    TestMethodId = originalReport.TestMethodId,
                    Status = TestReportStatus.Draft, // In-Process
                    Remarks = originalReport.Remarks,
                    IsRevision = true,
                    OriginalReportId = originalReport.Id,
                    RevisionSuffix = "A",
                    CreatedBy = createdBioId,
                    CreatedDate = DateTime.UtcNow
                };

                // Deep copy all Sections, Columns, Rows, and Cells
                foreach (var origSection in originalReport.Sections.Where(s => !s.IsDelete).OrderBy(s => s.DisplayOrder))
                {
                    var revSection = new TestReportSection
                    {
                        TestId = origSection.TestId,
                        TestName = origSection.TestName,
                        TemplateId = origSection.TemplateId,
                        TestMethodId = origSection.TestMethodId,
                        Description = origSection.Description,
                        Remarks = origSection.Remarks,
                        DisplayOrder = origSection.DisplayOrder,
                        CreatedBy = createdBioId,
                        CreatedDate = DateTime.UtcNow
                    };

                    // Map old column/row IDs to new column/row objects
                    var colMap = new Dictionary<int, ReportColumn>();
                    foreach (var origCol in origSection.Columns.Where(c => !c.IsDelete).OrderBy(c => c.Sequence))
                    {
                        var revCol = new ReportColumn
                        {
                            Name = origCol.Name,
                            DataType = origCol.DataType,
                            FieldType = origCol.FieldType,
                            Sequence = origCol.Sequence,
                            CreatedBy = createdBioId,
                            CreatedDate = DateTime.UtcNow
                        };
                        colMap[origCol.Id] = revCol;
                        revSection.Columns.Add(revCol);
                    }

                    var rowMap = new Dictionary<int, ReportRow>();
                    foreach (var origRow in origSection.Rows.Where(r => !r.IsDelete).OrderBy(r => r.Sequence))
                    {
                        var revRow = new ReportRow
                        {
                            Name = origRow.Name,
                            FieldType = origRow.FieldType,
                            Sequence = origRow.Sequence,
                            CreatedBy = createdBioId,
                            CreatedDate = DateTime.UtcNow
                        };
                        rowMap[origRow.Id] = revRow;
                        revSection.Rows.Add(revRow);
                    }

                    foreach (var origCell in origSection.Cells.Where(c => !c.IsDelete))
                    {
                        if (rowMap.TryGetValue(origCell.ReportRowId, out var mappedRow) &&
                            colMap.TryGetValue(origCell.ReportColumnId, out var mappedCol))
                        {
                            var revCell = new ReportCell
                            {
                                Row = mappedRow,
                                Column = mappedCol,
                                Value = origCell.Value,
                                CreatedBy = createdBioId,
                                CreatedDate = DateTime.UtcNow
                            };
                            revSection.Cells.Add(revCell);
                        }
                    }

                    revisionReport.Sections.Add(revSection);
                }

                _context.TestReports.Add(revisionReport);
                await _context.SaveChangesAsync();

                return await GetRevisionByIdAsync(revisionReport.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error creating revision report: {ex.Message}");
            }
        }

        // 4. GET REVISION BY ID
        public async Task<Result<TestReportDetailResponseDto>> GetRevisionByIdAsync(int id, bool includeExternal = true)
        {
            var report = await _context.TestReports
                .Include(r => r.TestRequest)
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDelete);

            if (report == null)
                return Result.Fail<TestReportDetailResponseDto>($"Revision report with ID {id} not found.");

            return await _reportService.GetReportByIdAsync(id, includeExternal);
        }

        // 5. GET REVISION COMPARISON (Original vs Revision side-by-side with difference flags)
        public async Task<Result<RevisionComparisonDto>> GetRevisionComparisonAsync(int revisionReportId)
        {
            try
            {
                var revReport = await _context.TestReports
                    .FirstOrDefaultAsync(r => r.Id == revisionReportId && !r.IsDelete);

                if (revReport == null)
                    return Result.Fail<RevisionComparisonDto>($"Revision report with ID {revisionReportId} not found.");

                if (!revReport.OriginalReportId.HasValue)
                    return Result.Fail<RevisionComparisonDto>("This report is not a revision of any original report.");

                var originalDetailResult = await _reportService.GetReportByIdAsync(revReport.OriginalReportId.Value);
                if (originalDetailResult.IsFailed)
                    return Result.Fail<RevisionComparisonDto>($"Could not retrieve original report details: {originalDetailResult.Errors.FirstOrDefault()?.Message}");

                var revisionDetailResult = await _reportService.GetReportByIdAsync(revisionReportId);
                if (revisionDetailResult.IsFailed)
                    return Result.Fail<RevisionComparisonDto>($"Could not retrieve revision report details: {revisionDetailResult.Errors.FirstOrDefault()?.Message}");

                var orig = originalDetailResult.Value;
                var rev = revisionDetailResult.Value;

                var differences = new List<CellDifferenceDto>();

                // Compare sections and cells
                foreach (var revSection in rev.TestSections)
                {
                    var origSection = orig.TestSections.FirstOrDefault(s => s.TestId == revSection.TestId);
                    if (origSection == null) continue;

                    // Build maps for rows and columns
                    var origCols = origSection.Columns.ToDictionary(c => c.Name.Trim().ToLowerInvariant(), c => c);
                    var revCols = revSection.Columns.ToDictionary(c => c.Id, c => c);
                    var origRows = origSection.Rows.ToDictionary(r => r.Name.Trim().ToLowerInvariant(), r => r);
                    var revRows = revSection.Rows.ToDictionary(r => r.Id, r => r);

                    foreach (var revCell in revSection.Cells)
                    {
                        if (!revRows.TryGetValue(revCell.RowId, out var rRow) || !revCols.TryGetValue(revCell.ColumnId, out var rCol))
                            continue;

                        var rowKey = rRow.Name.Trim().ToLowerInvariant();
                        var colKey = rCol.Name.Trim().ToLowerInvariant();

                        if (!origRows.TryGetValue(rowKey, out var oRow) || !origCols.TryGetValue(colKey, out var oCol))
                            continue;

                        var origCellMatch = origSection.Cells.FirstOrDefault(c => c.RowId == oRow.Id && c.ColumnId == oCol.Id);
                        var origVal = (origCellMatch?.Value ?? string.Empty).Trim();
                        var revVal = (revCell.Value ?? string.Empty).Trim();

                        if (!string.Equals(origVal, revVal, StringComparison.OrdinalIgnoreCase))
                        {
                            bool isConclusion = colKey.Contains("conclusion") ||
                                                string.Equals(origVal, "pass", StringComparison.OrdinalIgnoreCase) ||
                                                string.Equals(origVal, "fail", StringComparison.OrdinalIgnoreCase) ||
                                                string.Equals(revVal, "pass", StringComparison.OrdinalIgnoreCase) ||
                                                string.Equals(revVal, "fail", StringComparison.OrdinalIgnoreCase);

                            differences.Add(new CellDifferenceDto(
                                revSection.TestId,
                                revSection.TestName,
                                revCell.RowId,
                                rRow.Name,
                                revCell.ColumnId,
                                rCol.Name,
                                origVal,
                                revVal,
                                isConclusion
                            ));
                        }
                    }
                }

                return Result.Ok(new RevisionComparisonDto(orig, rev, differences));
            }
            catch (Exception ex)
            {
                return Result.Fail<RevisionComparisonDto>($"Error comparing revision report: {ex.Message}");
            }
        }

        // 6. UPDATE REVISION REPORT
        public async Task<Result<TestReportDetailResponseDto>> UpdateRevisionReportAsync(int revisionReportId, CreateOrUpdateTestReportRequestDto dto, int updatedBioId)
        {
            var revReport = await _context.TestReports
                .FirstOrDefaultAsync(r => r.Id == revisionReportId && !r.IsDelete);

            if (revReport == null)
                return Result.Fail<TestReportDetailResponseDto>($"Revision report with ID {revisionReportId} not found.");

            if (revReport.Status == TestReportStatus.Approved)
                return Result.Fail<TestReportDetailResponseDto>("Approved revision report cannot be modified.");

            // Explicitly associate DTO with revision report ID and revision flag
            dto = dto with { ReportId = revisionReportId, IsRevision = true };

            // Delegate saving cells to existing ReportService save logic
            var saveResult = await _reportService.SaveOrSubmitReportAsync(dto, updatedBioId);
            if (saveResult.IsFailed)
                return Result.Fail<TestReportDetailResponseDto>(saveResult.Errors.Select(e => e.Message));

            return await GetRevisionByIdAsync(revisionReportId);
        }

        // 7. CHECK REVISION
        public async Task<Result<TestReportDetailResponseDto>> CheckRevisionAsync(int revisionReportId, CheckTestReportDto? dto, int checkedBioId)
        {
            var result = await _reportService.CheckReportAsync(revisionReportId, dto, checkedBioId);
            if (result.IsFailed)
                return Result.Fail<TestReportDetailResponseDto>(result.Errors.Select(e => e.Message));

            return await GetRevisionByIdAsync(revisionReportId);
        }

        // 8. APPROVE REVISION
        public async Task<Result<TestReportDetailResponseDto>> ApproveRevisionAsync(int revisionReportId, ApproveTestReportDto? dto, int approvedBioId)
        {
            var result = await _reportService.ApproveReportAsync(revisionReportId, dto, approvedBioId);
            if (result.IsFailed)
                return Result.Fail<TestReportDetailResponseDto>(result.Errors.Select(e => e.Message));

            return await GetRevisionByIdAsync(revisionReportId);
        }

        // 9. REJECT REVISION
        public async Task<Result<TestReportDetailResponseDto>> RejectRevisionAsync(int revisionReportId, RejectTestReportDto? dto, int rejectedBioId)
        {
            var result = await _reportService.RejectReportAsync(revisionReportId, dto, rejectedBioId);
            if (result.IsFailed)
                return Result.Fail<TestReportDetailResponseDto>(result.Errors.Select(e => e.Message));

            return await GetRevisionByIdAsync(revisionReportId);
        }

        // 10. DELETE REVISION
        public async Task<Result> DeleteRevisionAsync(int revisionReportId, int userBioId)
        {
            var revReport = await _context.TestReports
                .FirstOrDefaultAsync(r => r.Id == revisionReportId && !r.IsDelete);

            if (revReport == null)
                return Result.Fail("Revision report not found.");

            if (revReport.Status == TestReportStatus.Approved)
                return Result.Fail("Cannot delete an approved revision report.");

            return await _reportService.DeleteReportAsync(revisionReportId, userBioId);
        }
    }
}
