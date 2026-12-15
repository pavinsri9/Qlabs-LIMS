using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.DTOs.WashCareInstructionDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using Testing_Module.Models.Entity;
using Testing_Module.Models.Enums;

namespace Qlabs.Services.Implementation
{
    public class TestRequestService : ITestRequestService
    {
        private readonly ITestRequestRepository _repository;
        private readonly IInternalAPIService _internalApiService;
        private readonly AppDbContext _context;

        public TestRequestService(
            ITestRequestRepository repository,
            IInternalAPIService internalApiService,
            AppDbContext context)
        {
            _repository = repository;
            _internalApiService = internalApiService;
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequestResponseDto>> CreateAsync(CreateTestRequestDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.JobNo))
                    return Result.Fail<TestRequestResponseDto>("Job number is required.");

                // Validate SampleType existence
                var sampleTypeExists = await _context.SampleTypes.AnyAsync(st => st.SampleId == dto.SampleTypeId && !st.IsDelete);
                if (!sampleTypeExists)
                    return Result.Fail<TestRequestResponseDto>($"SampleType with ID {dto.SampleTypeId} does not exist.");

                // Validate TestStandard existence
                var testStandardExists = await _context.TestStandards.AnyAsync(ts => ts.TestStandardId == dto.TestStandardId && !ts.IsDelete);
                if (!testStandardExists)
                    return Result.Fail<TestRequestResponseDto>($"TestStandard with ID {dto.TestStandardId} does not exist.");

                // Validate Level existence if provided
                if (dto.LevelId.HasValue && dto.LevelId.Value > 0)
                {
                    var levelExists = await _context.Levels.AnyAsync(l => l.LevelId == dto.LevelId.Value && !l.IsDelete);
                    if (!levelExists)
                        return Result.Fail<TestRequestResponseDto>($"Level with ID {dto.LevelId.Value} does not exist.");
                }

                // Validate Division existence if provided
                if (dto.DivisionId.HasValue && dto.DivisionId.Value > 0)
                {
                    var divisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == dto.DivisionId.Value && !d.IsDelete);
                    if (!divisionExists)
                        return Result.Fail<TestRequestResponseDto>($"Division with ID {dto.DivisionId.Value} does not exist.");
                }

                // Validate ColorClassification existence if provided
                if (dto.ColorClassificationId.HasValue && dto.ColorClassificationId.Value > 0)
                {
                    var colorClassificationExists = await _context.ColorClassifications.AnyAsync(cc => cc.Id == dto.ColorClassificationId.Value && !cc.IsDelete);
                    if (!colorClassificationExists)
                        return Result.Fail<TestRequestResponseDto>($"ColorClassification with ID {dto.ColorClassificationId.Value} does not exist.");
                }

                // Load relationships
                var washCares = await _context.WashCareInstructions
                    .Where(w => dto.WashCareIds.Contains(w.WashCareInstructionId) && !w.IsDelete)
                    .ToListAsync();

                if (dto.TestIds == null || !dto.TestIds.Any())
                    return Result.Fail<TestRequestResponseDto>("Please select at least one test.");

                var tests = await _context.Tests
                    .Where(t => dto.TestIds.Contains(t.Id) && !t.IsDelete)
                    .ToListAsync();

                if (!tests.Any())
                    return Result.Fail<TestRequestResponseDto>("Please select at least one valid test.");

                var customerReviews = await _context.CustomerReviews
                    .Where(cr => dto.CustomerReviewIds.Contains(cr.CustomerReviewId) && !cr.IsDelete)
                    .ToListAsync();

                var washCareImages = dto.WashCareImageFileNames?
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(fn => new TestRequestWashCareImage
                    {
                        ImageFileName = fn,
                        CreatedBy = userBioId,
                        CreatedDate = DateTime.UtcNow
                    }).ToList() ?? new List<TestRequestWashCareImage>();

                var barCode = await GenerateBarCodeAsync();
                var testReportNo = await GenerateTestReportNoAsync();

                var entity = new TestRequest
                {
                    Status              = TestRequestStatus.Received,
                    BarCode             = barCode,
                    TestReportNo        = testReportNo,
                    SampleTypeId        = dto.SampleTypeId,
                    TestStandardId      = dto.TestStandardId,
                    TestStageId         = dto.TestStageId,
                    LevelId             = dto.LevelId > 0 ? dto.LevelId : null,

                    // Customer Details
                    ApplicantBioId      = dto.ApplicantBioId > 0 ? dto.ApplicantBioId : dto.UserBioId,
                    DivisionId          = dto.DivisionId > 0 ? dto.DivisionId : (dto.ApplicantId > 0 ? dto.ApplicantId : null),
                    ConcernId           = dto.ConcernId > 0 ? dto.ConcernId : null,
                    ConcernAddressId    = dto.ConcernAddressId > 0 ? dto.ConcernAddressId : null,
                    ContactPersonName   = dto.ContactPersonName,
                    FmName              = dto.FmName,
                    Email               = dto.Email,
                    ContactNumber       = dto.ContactNumber,
                    JobId               = dto.JobId,
                    JobNoId             = dto.JobNoId ?? string.Empty,
                    FabricId            = dto.FabricId,
                    JobNo               = dto.JobNo.Trim(),
                    EndUse              = dto.EndUse,
                    Counts              = dto.Counts,
                    Dia                 = dto.Dia,
                    DcNo                = dto.DcNo,
                    Size                = dto.Size,
                    Lot                 = dto.Lot,
                    Destination         = dto.Destination,
                    Others              = dto.Others,
                    PrintTypeId         = dto.PrintTypeId,
                    ColorClassificationId = dto.ColorClassificationId > 0 ? dto.ColorClassificationId : null,
                    PrintColor          = dto.PrintColor,
                    SampleColor         = dto.SampleColor,
                    ServiceTime         = dto.ServiceTime,
                    RequireDate         = dto.RequireDate,
                    RequireTime         = dto.RequireTime,
                    IsSampleReturn      = dto.IsSampleReturn,
                    ReceivedUserBioId  = dto.ReceivedUserBioId,
                    ReceivedDate        = DateTime.UtcNow,
                    CreatedBy           = userBioId,
                    CreatedDate         = DateTime.UtcNow,
                    IsDelete            = false,
                    NumberOfWashes      = dto.NumberOfWashes,
                    WashLaunderingTemperature = dto.WashLaunderingTemperature,
                    FusingTemperature   = dto.FusingTemperature,
                    FusingDuration      = dto.FusingDuration,
                    FusingPressure      = dto.FusingPressure,
                    FusingMachineNo     = dto.FusingMachineNo,
                    ReferenceTestRequestId = dto.ReferenceTestRequestId,
                    WashCares           = washCares,
                    WashCareImages      = washCareImages,
                    Tests               = tests,
                    CustomerReviews     = customerReviews
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(createResult.Errors);

                var createdEntity = await _repository.GetByIdAsync(createResult.Value.TestRequestId) ?? createResult.Value;
                var responseDto = await BuildEnrichedResponseAsync(createdEntity, isReportApproved: false, filterFabricById: false);
                return Result.Ok(responseDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while creating test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL  — DB-only, zero internal API calls (optimized)
        // ------------------------------------------------------------------ //

        public async Task<Result<List<TestRequestSummaryDto>>> GetAllAsync()
        {
            try
            {
                // Delegates to the repository projection — 2 SQL queries total, no HTTP calls.
                // Full detail (FabricDetails, Combos) is available via GetByIdAsync.
                var summaries = (await _repository.GetAllSummaryAsync()).ToList();
                return Result.Ok(summaries);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestRequestSummaryDto>>($"Unexpected error while fetching test requests: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequestResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id, asNoTracking: true);
                if (entity == null)
                    return Result.Fail<TestRequestResponseDto>("Test request not found.");

                // Check approval status directly on indexed TestRequestId
                var isApproved = await _context.TestReports
                    .AsNoTracking()
                    .AnyAsync(r => !r.IsDelete && r.Status == TestReportStatus.Approved && r.TestRequestId == entity.TestRequestId);

                var responseDto = await BuildEnrichedResponseAsync(entity, isReportApproved: isApproved, filterFabricById: true);
                return Result.Ok(responseDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while fetching test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequestResponseDto>> UpdateAsync(int id, UpdateTestRequestDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.JobNo))
                    return Result.Fail<TestRequestResponseDto>("Job number is required.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestRequestResponseDto>("Test request not found.");

                // Validate if test report is already approved
                var isReportApproved = await _context.TestReports
                    .AsNoTracking()
                    .AnyAsync(r => !r.IsDelete && r.Status == TestReportStatus.Approved &&
                                   (r.TestRequestId == entity.TestRequestId || (!string.IsNullOrEmpty(entity.BarCode) && r.BarCode == entity.BarCode)));

                if (isReportApproved)
                    return Result.Fail<TestRequestResponseDto>("This test request cannot be edited because its test report has already been approved.");

                // Validate SampleType existence
                var sampleTypeExists = await _context.SampleTypes.AnyAsync(st => st.SampleId == dto.SampleTypeId && !st.IsDelete);
                if (!sampleTypeExists)
                    return Result.Fail<TestRequestResponseDto>($"SampleType with ID {dto.SampleTypeId} does not exist.");

                // Validate TestStandard existence
                var testStandardExists = await _context.TestStandards.AnyAsync(ts => ts.TestStandardId == dto.TestStandardId && !ts.IsDelete);
                if (!testStandardExists)
                    return Result.Fail<TestRequestResponseDto>($"TestStandard with ID {dto.TestStandardId} does not exist.");

                // Validate Level existence if provided
                if (dto.LevelId.HasValue && dto.LevelId.Value > 0)
                {
                    var levelExists = await _context.Levels.AnyAsync(l => l.LevelId == dto.LevelId.Value && !l.IsDelete);
                    if (!levelExists)
                        return Result.Fail<TestRequestResponseDto>($"Level with ID {dto.LevelId.Value} does not exist.");
                }

                // Validate Division existence if provided
                if (dto.DivisionId.HasValue && dto.DivisionId.Value > 0)
                {
                    var divisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == dto.DivisionId.Value && !d.IsDelete);
                    if (!divisionExists)
                        return Result.Fail<TestRequestResponseDto>($"Division with ID {dto.DivisionId.Value} does not exist.");
                }

                // Validate ColorClassification existence if provided
                if (dto.ColorClassificationId.HasValue && dto.ColorClassificationId.Value > 0)
                {
                    var colorClassificationExists = await _context.ColorClassifications.AnyAsync(cc => cc.Id == dto.ColorClassificationId.Value && !cc.IsDelete);
                    if (!colorClassificationExists)
                        return Result.Fail<TestRequestResponseDto>($"ColorClassification with ID {dto.ColorClassificationId.Value} does not exist.");
                }

                // Update relationships
                entity.WashCares.Clear();
                var washCares = await _context.WashCareInstructions
                    .Where(w => dto.WashCareIds.Contains(w.WashCareInstructionId) && !w.IsDelete)
                    .ToListAsync();
                foreach (var w in washCares) entity.WashCares.Add(w);

                // Wash Care Images - Soft Delete & Resurrection
                var existingWashCareImages = await _context.TestRequestWashCareImages
                    .IgnoreQueryFilters()
                    .Where(x => x.TestRequestId == entity.TestRequestId)
                    .ToListAsync();

                var targetImageFileNames = (dto.WashCareImageFileNames ?? new List<string>())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var now = DateTime.UtcNow;

                // Soft-delete images that are no longer selected
                foreach (var existing in existingWashCareImages)
                {
                    if (!targetImageFileNames.Contains(existing.ImageFileName))
                    {
                        if (!existing.IsDelete)
                        {
                            existing.IsDelete = true;
                            existing.UpdatedBy = userBioId;
                            existing.UpdateDate = now;
                        }
                    }
                }

                // Resurrect previously soft-deleted images or insert newly added ones
                foreach (var fileName in targetImageFileNames)
                {
                    var existing = existingWashCareImages.FirstOrDefault(x =>
                        string.Equals(x.ImageFileName, fileName, StringComparison.OrdinalIgnoreCase));

                    if (existing != null)
                    {
                        if (existing.IsDelete)
                        {
                            existing.IsDelete = false;
                            existing.UpdatedBy = userBioId;
                            existing.UpdateDate = now;
                        }
                    }
                    else
                    {
                        var newImage = new TestRequestWashCareImage
                        {
                            TestRequestId = entity.TestRequestId,
                            ImageFileName = fileName,
                            IsDelete = false,
                            CreatedBy = userBioId,
                            CreatedDate = now
                        };
                        _context.TestRequestWashCareImages.Add(newImage);
                        entity.WashCareImages.Add(newImage);
                    }
                }

                if (dto.TestIds == null || !dto.TestIds.Any())
                    return Result.Fail<TestRequestResponseDto>("Please select at least one test.");

                var tests = await _context.Tests
                    .Where(t => dto.TestIds.Contains(t.Id) && !t.IsDelete)
                    .ToListAsync();

                if (!tests.Any())
                    return Result.Fail<TestRequestResponseDto>("Please select at least one valid test.");

                entity.Tests.Clear();
                foreach (var t in tests) entity.Tests.Add(t);

                entity.CustomerReviews.Clear();
                var customerReviews = await _context.CustomerReviews
                    .Where(cr => dto.CustomerReviewIds.Contains(cr.CustomerReviewId) && !cr.IsDelete)
                    .ToListAsync();
                foreach (var cr in customerReviews) entity.CustomerReviews.Add(cr);

                entity.Status              = dto.Status;
                entity.SampleTypeId        = dto.SampleTypeId;
                entity.TestStandardId      = dto.TestStandardId;
                entity.TestStageId         = dto.TestStageId;
                entity.LevelId             = dto.LevelId > 0 ? dto.LevelId : null;

                if (dto.ColorClassificationId.HasValue && dto.ColorClassificationId.Value > 0)
                {
                    var colorClassificationExists = await _context.ColorClassifications.AnyAsync(cc => cc.Id == dto.ColorClassificationId.Value && !cc.IsDelete);
                    if (!colorClassificationExists)
                        return Result.Fail<TestRequestResponseDto>($"ColorClassification with ID {dto.ColorClassificationId.Value} does not exist.");
                }

                // Customer Details
                entity.ApplicantBioId      = dto.ApplicantBioId > 0 ? dto.ApplicantBioId : dto.UserBioId;
                entity.DivisionId          = dto.DivisionId > 0 ? dto.DivisionId : (dto.ApplicantId > 0 ? dto.ApplicantId : null);
                entity.ConcernId           = dto.ConcernId > 0 ? dto.ConcernId : null;
                entity.ConcernAddressId    = dto.ConcernAddressId > 0 ? dto.ConcernAddressId : null;
                entity.ContactPersonName   = dto.ContactPersonName;
                entity.FmName              = dto.FmName;
                entity.Email               = dto.Email;
                entity.ContactNumber       = dto.ContactNumber;
                entity.JobId               = dto.JobId;
                entity.JobNoId             = dto.JobNoId ?? string.Empty;
                entity.FabricId            = dto.FabricId;
                entity.JobNo               = dto.JobNo.Trim();
                entity.EndUse              = dto.EndUse;
                entity.Counts              = dto.Counts;
                entity.Dia                 = dto.Dia;
                entity.DcNo                = dto.DcNo;
                entity.Size                = dto.Size;
                entity.Lot                 = dto.Lot;
                entity.Destination         = dto.Destination;
                entity.Others              = dto.Others;
                entity.PrintTypeId         = dto.PrintTypeId;
                entity.ColorClassificationId = dto.ColorClassificationId > 0 ? dto.ColorClassificationId : null;
                entity.PrintColor          = dto.PrintColor;
                entity.SampleColor         = dto.SampleColor;
                entity.ServiceTime         = dto.ServiceTime;
                entity.RequireDate         = dto.RequireDate;
                entity.RequireTime         = dto.RequireTime;
                entity.IsSampleReturn      = dto.IsSampleReturn;
                entity.ReceivedUserBioId   = dto.ReceivedUserBioId;
                entity.NumberOfWashes      = dto.NumberOfWashes;
                entity.WashLaunderingTemperature = dto.WashLaunderingTemperature;
                entity.FusingTemperature   = dto.FusingTemperature;
                entity.FusingDuration      = dto.FusingDuration;
                entity.FusingPressure      = dto.FusingPressure;
                entity.FusingMachineNo     = dto.FusingMachineNo;
                entity.ReferenceTestRequestId = dto.ReferenceTestRequestId;
                entity.UpdatedBy           = userBioId;
                entity.UpdateDate          = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(updateResult.Errors);

                // Synchronize with existing TestReport if one exists and is NOT Approved
                await SynchronizeTestReportSectionsAsync(entity, userBioId);

                var reloaded = await _repository.GetByIdAsync(entity.TestRequestId, asNoTracking: true) ?? entity;
                var responseDto = await BuildEnrichedResponseAsync(reloaded, isReportApproved: false, filterFabricById: false);
                return Result.Ok(responseDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while updating test request: {ex.Message}");
            }
        }

        private async Task SynchronizeTestReportSectionsAsync(TestRequest testRequest, int userBioId)
        {
            try
            {
                var report = await _context.TestReports
                    .Include(r => r.Sections)
                        .ThenInclude(s => s.Columns)
                    .Include(r => r.Sections)
                        .ThenInclude(s => s.Rows)
                    .FirstOrDefaultAsync(r => r.TestRequestId == testRequest.TestRequestId && !r.IsDelete);

                if (report == null && !string.IsNullOrWhiteSpace(testRequest.BarCode))
                {
                    report = await _context.TestReports
                        .Include(r => r.Sections)
                            .ThenInclude(s => s.Columns)
                        .Include(r => r.Sections)
                            .ThenInclude(s => s.Rows)
                        .FirstOrDefaultAsync(r => r.BarCode == testRequest.BarCode && !r.IsDelete);
                }

                // Strictly keep approved reports locked. Only synchronize Draft, Pending, or Reject
                if (report == null || report.Status == TestReportStatus.Approved)
                {
                    return;
                }

                var activeTestIds = testRequest.Tests.Where(t => !t.IsDelete).Select(t => t.Id).ToHashSet();

                // 1. Soft-delete sections whose test was removed from the test request
                foreach (var sec in report.Sections.Where(s => !s.IsDelete))
                {
                    if (!activeTestIds.Contains(sec.TestId))
                    {
                        sec.IsDelete = true;
                        sec.UpdateDate = DateTime.UtcNow;
                        sec.UpdatedBy = userBioId;
                    }
                }

                // 2. Add sections for newly added tests
                var existingTestIds = report.Sections.Where(s => !s.IsDelete).Select(s => s.TestId).ToHashSet();
                var testsToAdd = testRequest.Tests.Where(t => !t.IsDelete && !existingTestIds.Contains(t.Id)).ToList();

                if (testsToAdd.Any())
                {
                    int maxOrder = report.Sections.Any() ? report.Sections.Max(s => s.DisplayOrder) : 0;

                    foreach (var test in testsToAdd)
                    {
                        ReportTemplate? template = null;
                        if (test.ReportTemplateId.HasValue)
                        {
                            template = await _context.ReportTemplates
                                .Include(t => t.Columns)
                                .Include(t => t.Rows)
                                .FirstOrDefaultAsync(t => t.Id == test.ReportTemplateId.Value && !t.IsDelete);
                        }

                        var newSection = new TestReportSection
                        {
                            TestReportId        = report.Id,
                            TestId              = test.Id,
                            TemplateId          = template?.Id ?? test.ReportTemplateId,
                            TemplateVersionUsed = template?.Version ?? 1,
                            TestName            = test.TestName,
                            Description         = template?.Description,
                            Remarks             = template?.Note,
                            DisplayOrder        = ++maxOrder,
                            CreatedBy           = userBioId,
                            CreatedDate         = DateTime.UtcNow,
                            UpdateDate          = DateTime.UtcNow
                        };

                        if (template != null && template.Columns.Any())
                        {
                            newSection.Columns = template.Columns
                                .Where(c => c.IsActive && !c.IsDelete)
                                .OrderBy(c => c.Sequence)
                                .Select(c => new ReportColumn
                                {
                                    Name                   = c.Name,
                                    DataType               = c.DataType,
                                    Sequence               = c.Sequence,
                                    FieldType              = FieldType.Primary,
                                    SourceTemplateColumnId = c.Id,
                                    CreatedBy              = userBioId,
                                    CreatedDate            = DateTime.UtcNow
                                }).ToList();
                        }

                        if (template != null && template.Rows.Any())
                        {
                            newSection.Rows = template.Rows
                                .Where(r => r.IsActive && !r.IsDelete)
                                .OrderBy(r => r.Sequence)
                                .Select(r => new ReportRow
                                {
                                    Name                = r.Name,
                                    Sequence            = r.Sequence,
                                    FieldType           = FieldType.Primary,
                                    SourceTemplateRowId = r.Id,
                                    CreatedBy           = userBioId,
                                    CreatedDate         = DateTime.UtcNow
                                }).ToList();
                        }

                        _context.TestReportSections.Add(newSection);
                    }
                }

                report.UpdateDate = DateTime.UtcNow;
                report.UpdatedBy = userBioId;
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Best-effort sync during TestRequest update; reconciliation also occurs dynamically on report retrieval
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE STATUS
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequestResponseDto>> UpdateStatusAsync(int id, TestRequestStatus status, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestRequestResponseDto>("Test request not found.");

                // Validate if test report is already approved
                var isReportApproved = await _context.TestReports
                    .AsNoTracking()
                    .AnyAsync(r => !r.IsDelete && r.Status == TestReportStatus.Approved &&
                                   (r.TestRequestId == entity.TestRequestId || (!string.IsNullOrEmpty(entity.BarCode) && r.BarCode == entity.BarCode)));

                if (isReportApproved)
                    return Result.Fail<TestRequestResponseDto>("This test request cannot be modified because its test report has already been approved.");

                entity.Status     = status;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(updateResult.Errors);

                var responseDto = await BuildEnrichedResponseAsync(entity, isReportApproved: false, filterFabricById: false);
                return Result.Ok(responseDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while updating test request status: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE
        // ------------------------------------------------------------------ //

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail("Test request not found.");

                // Validate if test report is already approved
                var isReportApproved = await _context.TestReports
                    .AsNoTracking()
                    .AnyAsync(r => !r.IsDelete && r.Status == TestReportStatus.Approved &&
                                   (r.TestRequestId == entity.TestRequestId || (!string.IsNullOrEmpty(entity.BarCode) && r.BarCode == entity.BarCode)));

                if (isReportApproved)
                    return Result.Fail("This test request cannot be deleted because its test report has already been approved.");

                entity.IsDelete   = true;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                // Also soft-delete active wash care images for this test request
                var activeWashCareImages = await _context.TestRequestWashCareImages
                    .Where(x => x.TestRequestId == entity.TestRequestId && !x.IsDelete)
                    .ToListAsync();
                foreach (var img in activeWashCareImages)
                {
                    img.IsDelete = true;
                    img.UpdatedBy = userBioId;
                    img.UpdateDate = DateTime.UtcNow;
                }

                var result = await _repository.UpdateAsync(entity);
                return result.IsFailed ? Result.Fail(result.Errors) : Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while deleting test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER FOR MERGING DB DATA & INTERNAL API RESPONSE
        // ------------------------------------------------------------------ //

        private async Task<TestRequestResponseDto> BuildEnrichedResponseAsync(
            TestRequest entity,
            bool isReportApproved = false,
            bool filterFabricById = false)
        {
            var jobIdStr = entity.JobId.ToString();

            var fabricTask = _internalApiService.GetFabricDetailsAsync(jobIdStr);
            var comboTask = _internalApiService.GetOrderComboAsync(jobIdStr, entity.JobNoId ?? string.Empty, entity.FabricId.ToString());
            var applicantTask = entity.ApplicantBioId > 0
                ? _internalApiService.GetNameByBioIdAsync(entity.ApplicantBioId)
                : Task.FromResult(Result.Ok(new UserDetailsDto()));
            var washCareTask = !string.IsNullOrWhiteSpace(entity.JobNo)
                ? _internalApiService.GetWashCareImagesByJobNoAsync(entity.JobNo)
                : Task.FromResult(Result.Ok(new List<WashCareImageItemDto>()));
            var concernsTask = entity.ConcernId.HasValue && entity.ConcernId.Value > 0
                ? _internalApiService.GetConcernDetailsAsync()
                : Task.FromResult(Result.Ok(new List<ConcernDetailsDto>()));
            var concernAddressTask = entity.ConcernId.HasValue && entity.ConcernId.Value > 0 && entity.ConcernAddressId.HasValue && entity.ConcernAddressId.Value > 0
                ? _internalApiService.GetConcernAddressAsync(entity.ConcernId.Value, entity.ConcernAddressId.Value)
                : Task.FromResult(Result.Ok(new List<ConcernAddressDto>()));

            await Task.WhenAll(fabricTask, comboTask, applicantTask, washCareTask, concernsTask, concernAddressTask);

            var fabricResult = await fabricTask;
            var fabricList = fabricResult.IsSuccess && fabricResult.Value != null
                ? (filterFabricById ? fabricResult.Value.Where(f => f.FabricId == entity.FabricId).ToList() : fabricResult.Value)
                : null;

            var comboResult = await comboTask;
            var applicantResult = await applicantTask;
            var washCareResult = await washCareTask;
            var concernsResult = await concernsTask;
            var concernAddressResult = await concernAddressTask;

            string? facilityName = null;
            if (entity.ConcernId.HasValue && entity.ConcernId.Value > 0 && concernsResult.IsSuccess && concernsResult.Value != null)
            {
                var concernMatch = concernsResult.Value.FirstOrDefault(c => c.ConcernId == entity.ConcernId.Value);
                if (concernMatch != null)
                {
                    facilityName = !string.IsNullOrWhiteSpace(concernMatch.ConcernName)
                        ? concernMatch.ConcernName
                        : concernMatch.DisplayName;
                }
            }

            string? facilityAddress = null;
            if (entity.ConcernAddressId.HasValue && entity.ConcernAddressId.Value > 0 && concernAddressResult.IsSuccess && concernAddressResult.Value != null)
            {
                var addrMatch = concernAddressResult.Value.FirstOrDefault(a => a.AddressId == entity.ConcernAddressId.Value)
                                ?? concernAddressResult.Value.FirstOrDefault();
                if (addrMatch != null)
                {
                    facilityAddress = addrMatch.FullAddress;
                }
            }

            return MapToResponseDto(
                entity,
                fabricList,
                comboResult.IsSuccess ? comboResult.Value : null,
                isReportApproved,
                applicantResult.IsSuccess ? applicantResult.Value?.EmpName : null,
                washCareResult.IsSuccess ? washCareResult.Value : null,
                facilityName,
                facilityAddress);
        }

        private static TestRequestResponseDto MapToResponseDto(
            TestRequest entity,
            List<FabricDetailsDto>? fabricDetails,
            OrderComboResponseDto? comboDetails,
            bool isReportApproved = false,
            string? applicantName = null,
            List<WashCareImageItemDto>? externalWashCareImages = null,
            string? facilityName = null,
            string? facilityAddress = null)
        {
            var header = comboDetails?.JobDetails?.FirstOrDefault();

            return new TestRequestResponseDto
            {
                TestRequestId       = entity.TestRequestId,
                Status              = entity.Status,
                BarCode             = entity.BarCode,
                TestReportNo        = entity.TestReportNo,
                SampleTypeId         = entity.SampleTypeId,
                SampleTypeName       = entity.SampleType?.SampleName ?? string.Empty,
                TestStandardId       = entity.TestStandardId,
                TestStandardName     = entity.TestStandard?.TestStandardName ?? string.Empty,
                TestStageId          = entity.TestStageId,
                TestStageName        = entity.TestStage?.Name ?? string.Empty,
                LevelId             = entity.LevelId,
                LevelName           = entity.Level?.LevelName ?? string.Empty,

                // Customer Details
                ApplicantBioId      = entity.ApplicantBioId,
                UserBioId           = entity.ApplicantBioId,
                ApplicantName       = applicantName,
                DivisionId          = entity.DivisionId,
                DivisionHeadName    = entity.Division?.Name,
                DivisionCategory    = entity.Division?.Category.ToString(),
                ConcernId           = entity.ConcernId,
                FacilityName        = facilityName,
                ConcernAddressId    = entity.ConcernAddressId,
                FacilityAddress     = facilityAddress,
                ContactPersonName   = entity.ContactPersonName,
                FmName              = entity.FmName,
                Email               = entity.Email,
                ContactNumber       = entity.ContactNumber,
                JobId               = entity.JobId,
                JobNoId             = entity.JobNoId,
                FabricId            = entity.FabricId,
                JobNo                = entity.JobNo,
                EndUse               = entity.EndUse,
                Counts               = entity.Counts,
                Dia                  = entity.Dia,
                DcNo                 = entity.DcNo,
                Size                 = entity.Size,
                Lot                  = entity.Lot,
                Destination          = entity.Destination,
                Others               = entity.Others,
                ServiceTime          = entity.ServiceTime,
                RequireDate          = entity.RequireDate,
                RequireTime          = entity.RequireTime,
                IsSampleReturn       = entity.IsSampleReturn,
                ReceivedUserBioId   = entity.ReceivedUserBioId,
                ReceivedDate         = entity.ReceivedDate,

                NumberOfWashes       = entity.NumberOfWashes,
                WashLaunderingTemperature = entity.WashLaunderingTemperature,
                FusingTemperature    = entity.FusingTemperature,
                FusingDuration       = entity.FusingDuration,
                FusingPressure       = entity.FusingPressure,
                FusingMachineNo      = entity.FusingMachineNo,

                // DB-stored fields
                PrintTypeId             = entity.PrintTypeId,
                PrintTypeName           = entity.PrintTypeNav?.PrintTyp,
                ColorClassificationId   = entity.ColorClassificationId,
                ColorClassificationName = entity.ColorClassification?.ClassificationName,
                PrintColor              = entity.PrintColor,
                SampleColor             = entity.SampleColor,

                // Combined Internal API Objects
                FabricDetails       = fabricDetails ?? new List<FabricDetailsDto>(),
                Combos              = comboDetails?.Combos ?? new List<ComboDto>(),

                // Mapped helper fields from Internal API Header
                StyleNo             = header?.StyleNo,
                Buyer               = header?.Buyer,
                AgeGroup            = header?.AgeGroup,
                OrderNo             = header?.OrderNo,

                // Relationships
                WashCares = entity.WashCares.Select(w => new WashCareInstructionResponseDto
                {
                    WashCareInstructionId   = w.WashCareInstructionId,
                    GroupId                 = w.GroupId,
                    WashCareInstructionName = w.WashCareInstructionName
                }).ToList(),

                WashCareImages = entity.WashCareImages.Where(img => !img.IsDelete).Select(img =>
                {
                    var matched = externalWashCareImages?.FirstOrDefault(x =>
                        string.Equals(x.ImageFileName, img.ImageFileName, StringComparison.OrdinalIgnoreCase));

                    return new TestRequestWashCareImageDto
                    {
                        ImageFileName = img.ImageFileName,
                        WashCareGroup = matched?.WashCareGroup,
                        Instruction   = matched?.Instruction
                    };
                }).ToList(),

                Tests = entity.Tests.Select(t => new TestResponseDto
                {
                    Id           = t.Id,
                    TestName     = t.TestName,
                    Remarks      = t.Remarks,
                    CategoryId   = (int?)t.CategoryId,
                    CategoryName = t.CategoryId == TestCategory.PhysicalTest ? "Physical Test" : (t.CategoryId == TestCategory.ColourFastnessTest ? "Colour Fastness Test" : null)
                }).ToList(),

                CustomerReviews = entity.CustomerReviews.Select(cr => new CustomerReviewResponseDto
                {
                    CustomerReviewId = cr.CustomerReviewId,
                    Review           = cr.Review,
                    IsActive         = cr.IsActive
                }).ToList(),

                // Lineage / Reference tracking
                ReferenceTestRequestId = entity.ReferenceTestRequestId,
                ReferenceTestReportNo  = entity.ReferenceTestRequest?.TestReportNo,

                // Report Status Indicator
                IsReportApproved = isReportApproved
            };
        }

        private async Task<string> GenerateBarCodeAsync()
        {
            var appId = "26";
            var now = DateTime.UtcNow;
            var yearStr = now.ToString("yy");
            var monthStr = now.ToString("MM");
            var prefix = $"{appId}{yearStr}{monthStr}";

            var lastBarCode = await _repository.GetLastBarCodeAsync();
            long nextSequence = 1;

            if (!string.IsNullOrWhiteSpace(lastBarCode) && lastBarCode.Length >= 6)
            {
                var lastSeqStr = lastBarCode.Substring(lastBarCode.Length - 6);
                if (long.TryParse(lastSeqStr, out var lastSeq))
                {
                    nextSequence = lastSeq + 1;
                }
            }

            return $"{prefix}{nextSequence:D6}";
        }

        private async Task<string> GenerateTestReportNoAsync()
        {
            var prefix = "THM/SIT/TR/S";
            var lastReportNo = await _repository.GetLastTestReportNoAsync();
            long nextSequence = 1;

            if (!string.IsNullOrWhiteSpace(lastReportNo))
            {
                if (lastReportNo.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    var lastSeqStr = lastReportNo.Substring(prefix.Length);
                    if (long.TryParse(lastSeqStr, out var lastSeq))
                    {
                        nextSequence = lastSeq + 1;
                    }
                }
                else if (lastReportNo.Length >= 5)
                {
                    var lastSeqStr = lastReportNo.Substring(lastReportNo.Length - 5);
                    if (long.TryParse(lastSeqStr, out var lastSeq))
                    {
                        nextSequence = lastSeq + 1;
                    }
                }
            }

            return $"{prefix}{nextSequence:D5}";
        }

        public async Task<Result<List<TestReportNumberLookupDto>>> GetAllTestReportNumbersAsync()
        {
            try
            {
                var numbers = await _repository.GetAllTestReportNumbersAsync();
                return Result.Ok(numbers);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestReportNumberLookupDto>>($"Error retrieving test report numbers: {ex.Message}");
            }
        }
    }
}
