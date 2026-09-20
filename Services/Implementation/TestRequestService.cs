using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs;
using Qlabs.Models.DTOs.ColorFastnessDto;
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

                // Validate Applicant existence if provided
                if (dto.ApplicantId.HasValue && dto.ApplicantId.Value > 0)
                {
                    var applicantExists = await _context.Applicants.AnyAsync(a => a.ApplicantId == dto.ApplicantId.Value && !a.IsDelete);
                    if (!applicantExists)
                        return Result.Fail<TestRequestResponseDto>($"Applicant with ID {dto.ApplicantId.Value} does not exist.");
                }

                // Load relationships
                var washCares = await _context.WashCareInstructions
                    .Where(w => dto.WashCareIds.Contains(w.WashCareInstructionId) && !w.IsDelete)
                    .ToListAsync();

                var tests = await _context.Tests
                    .Where(t => dto.TestIds.Contains(t.Id) && !t.IsDelete)
                    .ToListAsync();

                var customerReviews = await _context.CustomerReviews
                    .Where(cr => dto.CustomerReviewIds.Contains(cr.CustomerReviewId) && !cr.IsDelete)
                    .ToListAsync();

                var colorFastnesses = await _context.ColorFastnesses
                    .Where(cf => dto.ColorFastnessIds.Contains(cf.ColorFastnessId) && !cf.IsDelete)
                    .ToListAsync();

                var barCode = await GenerateBarCodeAsync();
                var testReportNo = await GenerateTestReportNoAsync();

                var entity = new TestRequest
                {
                    Status              = TestRequestStatus.Received,
                    BarCode             = barCode,
                    TestReportNo        = testReportNo,
                    SampleTypeId        = dto.SampleTypeId,
                    TestStandardId      = dto.TestStandardId,
                    LevelId             = dto.LevelId > 0 ? dto.LevelId : null,

                    // Customer Details
                    UserBioId           = dto.UserBioId,
                    ApplicantId         = dto.ApplicantId > 0 ? dto.ApplicantId : null,
                    ContactPersonName   = dto.ContactPersonName,
                    Address             = dto.Address,
                    Email               = dto.Email,
                    ContactNumber       = dto.ContactNumber,
                    GarmentCareId       = dto.GarmentCareId,
                    GarmentCareValue    = dto.GarmentCareValue,

                    JobId               = dto.JobId,
                    JobNoId             = dto.JobNoId ?? string.Empty,
                    FabricId            = dto.FabricId,
                    JobNo               = dto.JobNo.Trim(),
                    Brand               = dto.Brand,
                    EndUse              = dto.EndUse,
                    Counts              = dto.Counts,
                    Dia                 = dto.Dia,
                    Size                = dto.Size,
                    BuyingOffice        = dto.BuyingOffice,
                    Lot                 = dto.Lot,
                    Destination         = dto.Destination,
                    Others              = dto.Others,
                    PrintType           = dto.PrintType,
                    PrintColor          = dto.PrintColor,
                    FusingSpecification  = dto.FusingSpecification,
                    ServiceTime         = dto.ServiceTime,
                    RequireDate         = dto.RequireDate,
                    RequireTime         = dto.RequireTime,
                    ReceivedUserBioId  = dto.ReceivedUserBioId,
                    ReceivedDate        = DateTime.UtcNow,
                    CreatedBy           = userBioId,
                    CreatedDate         = DateTime.UtcNow,
                    IsDelete            = false,
                    WashCares           = washCares,
                    Tests               = tests,
                    CustomerReviews     = customerReviews,
                    ColorFastnesses     = colorFastnesses
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(createResult.Errors);

                var createdEntity = await _repository.GetByIdAsync(createResult.Value.TestRequestId) ?? createResult.Value;

                var fabricResult = await _internalApiService.GetFabricDetailsAsync(entity.JobId.ToString());
                var comboResult = await _internalApiService.GetOrderComboAsync(entity.JobId.ToString(), entity.JobNoId, entity.FabricId.ToString());

                return Result.Ok(MapToResponseDto(
                    createdEntity,
                    fabricResult.IsSuccess ? fabricResult.Value : null,
                    comboResult.IsSuccess ? comboResult.Value : null));
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while creating test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<TestRequestResponseDto>>> GetAllAsync()
        {
            try
            {
                var entities = (await _repository.GetAllAsync()).ToList();

                // Pre-fetch approved test reports by TestRequestId and BarCode for O(1) lookup
                var approvedReports = await _context.TestReports
                    .AsNoTracking()
                    .Where(r => !r.IsDelete && r.Status == TestReportStatus.Approved)
                    .Select(r => new { r.TestRequestId, r.BarCode })
                    .ToListAsync();

                var approvedRequestIds = approvedReports.Where(r => r.TestRequestId > 0).Select(r => r.TestRequestId).ToHashSet();
                var approvedBarcodes = approvedReports.Where(r => !string.IsNullOrEmpty(r.BarCode)).Select(r => r.BarCode).ToHashSet();

                // 1. Collect distinct JobIds and combo query parameters to avoid duplicate network calls
                var distinctJobIds = entities
                    .Where(e => e.JobId > 0)
                    .Select(e => e.JobId.ToString())
                    .Distinct()
                    .ToList();

                var distinctComboKeys = entities
                    .Where(e => e.JobId > 0)
                    .Select(e => (JobId: e.JobId.ToString(), JobNoId: e.JobNoId ?? string.Empty, FabricId: e.FabricId.ToString()))
                    .Distinct()
                    .ToList();

                // 2. Fetch all unique fabric details and order combos in parallel (O(1) roundtrips instead of O(2*N))
                var fabricTasks = distinctJobIds.ToDictionary(
                    id => id,
                    id => _internalApiService.GetFabricDetailsAsync(id)
                );

                var comboTasks = distinctComboKeys.ToDictionary(
                    key => key,
                    key => _internalApiService.GetOrderComboAsync(key.JobId, key.JobNoId, key.FabricId)
                );

                await Task.WhenAll(
                    Task.WhenAll(fabricTasks.Values),
                    Task.WhenAll(comboTasks.Values)
                );

                // 3. Build fast lookup maps
                var fabricMap = new Dictionary<string, List<FabricDetailsDto>?>();
                foreach (var (jobId, task) in fabricTasks)
                {
                    var res = task.Result;
                    fabricMap[jobId] = (res.IsSuccess && res.Value != null) ? res.Value : null;
                }

                var comboMap = new Dictionary<(string JobId, string JobNoId, string FabricId), OrderComboResponseDto?>();
                foreach (var (key, task) in comboTasks)
                {
                    var res = task.Result;
                    comboMap[key] = (res.IsSuccess && res.Value != null) ? res.Value : null;
                }

                // 4. Map in-memory
                var resultList = new List<TestRequestResponseDto>(entities.Count);
                foreach (var entity in entities)
                {
                    var jobIdStr = entity.JobId.ToString();
                    var comboKey = (jobIdStr, entity.JobNoId ?? string.Empty, entity.FabricId.ToString());

                    List<FabricDetailsDto>? matchingFabrics = null;
                    if (fabricMap.TryGetValue(jobIdStr, out var fabrics) && fabrics != null)
                    {
                        matchingFabrics = fabrics.Where(f => f.FabricId == entity.FabricId).ToList();
                    }

                    comboMap.TryGetValue(comboKey, out var comboResult);

                    var isApproved = approvedRequestIds.Contains(entity.TestRequestId) ||
                                     (!string.IsNullOrEmpty(entity.BarCode) && approvedBarcodes.Contains(entity.BarCode));

                    resultList.Add(MapToResponseDto(
                        entity,
                        matchingFabrics,
                        comboResult,
                        isApproved));
                }

                return Result.Ok(resultList);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestRequestResponseDto>>($"Unexpected error while fetching test requests: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<TestRequestResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestRequestResponseDto>("Test request not found.");

                var jobIdStr = entity.JobId.ToString();

                // Fetch fabric details, combo details, and report approval status concurrently
                var fabricTask = _internalApiService.GetFabricDetailsAsync(jobIdStr);
                var comboTask = _internalApiService.GetOrderComboAsync(jobIdStr, entity.JobNoId ?? string.Empty, entity.FabricId.ToString());
                var isApprovedTask = _context.TestReports
                    .AsNoTracking()
                    .AnyAsync(r => !r.IsDelete && r.Status == TestReportStatus.Approved &&
                                   (r.TestRequestId == entity.TestRequestId || (!string.IsNullOrEmpty(entity.BarCode) && r.BarCode == entity.BarCode)));

                await Task.WhenAll(fabricTask, comboTask, isApprovedTask);

                var fabricResult = await fabricTask;
                var fabricList = fabricResult.IsSuccess && fabricResult.Value != null
                    ? fabricResult.Value.Where(f => f.FabricId == entity.FabricId).ToList()
                    : null;

                var comboResult = await comboTask;
                var isApproved = await isApprovedTask;

                return Result.Ok(MapToResponseDto(
                    entity,
                    fabricList,
                    comboResult.IsSuccess ? comboResult.Value : null,
                    isApproved));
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

                // Validate Applicant existence if provided
                if (dto.ApplicantId.HasValue && dto.ApplicantId.Value > 0)
                {
                    var applicantExists = await _context.Applicants.AnyAsync(a => a.ApplicantId == dto.ApplicantId.Value && !a.IsDelete);
                    if (!applicantExists)
                        return Result.Fail<TestRequestResponseDto>($"Applicant with ID {dto.ApplicantId.Value} does not exist.");
                }

                // Update relationships
                entity.WashCares = await _context.WashCareInstructions
                    .Where(w => dto.WashCareIds.Contains(w.WashCareInstructionId) && !w.IsDelete)
                    .ToListAsync();

                entity.Tests = await _context.Tests
                    .Where(t => dto.TestIds.Contains(t.Id) && !t.IsDelete)
                    .ToListAsync();

                entity.CustomerReviews = await _context.CustomerReviews
                    .Where(cr => dto.CustomerReviewIds.Contains(cr.CustomerReviewId) && !cr.IsDelete)
                    .ToListAsync();

                entity.ColorFastnesses = await _context.ColorFastnesses
                    .Where(cf => dto.ColorFastnessIds.Contains(cf.ColorFastnessId) && !cf.IsDelete)
                    .ToListAsync();

                if (!string.IsNullOrWhiteSpace(dto.BarCode))
                    entity.BarCode         = dto.BarCode.Trim();

                entity.Status              = dto.Status;
                entity.SampleTypeId        = dto.SampleTypeId;
                entity.TestStandardId      = dto.TestStandardId;
                entity.LevelId             = dto.LevelId > 0 ? dto.LevelId : null;

                // Customer Details
                entity.UserBioId           = dto.UserBioId;
                entity.ApplicantId         = dto.ApplicantId > 0 ? dto.ApplicantId : null;
                entity.ContactPersonName   = dto.ContactPersonName;
                entity.Address             = dto.Address;
                entity.Email               = dto.Email;
                entity.ContactNumber       = dto.ContactNumber;
                entity.GarmentCareId       = dto.GarmentCareId;
                entity.GarmentCareValue    = dto.GarmentCareValue;

                entity.JobId               = dto.JobId;
                entity.JobNoId             = dto.JobNoId ?? string.Empty;
                entity.FabricId            = dto.FabricId;
                entity.JobNo               = dto.JobNo.Trim();
                entity.Brand               = dto.Brand;
                entity.EndUse              = dto.EndUse;
                entity.Counts              = dto.Counts;
                entity.Dia                 = dto.Dia;
                entity.Size                = dto.Size;
                entity.BuyingOffice        = dto.BuyingOffice;
                entity.Lot                 = dto.Lot;
                entity.Destination         = dto.Destination;
                entity.Others              = dto.Others;
                entity.PrintType           = dto.PrintType;
                entity.PrintColor          = dto.PrintColor;
                entity.FusingSpecification  = dto.FusingSpecification;
                entity.ServiceTime         = dto.ServiceTime;
                entity.RequireDate         = dto.RequireDate;
                entity.RequireTime         = dto.RequireTime;
                entity.ReceivedUserBioId   = dto.ReceivedUserBioId;
                entity.UpdatedBy           = userBioId;
                entity.UpdateDate          = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(updateResult.Errors);

                // Synchronize with existing TestReport if one exists and is NOT Approved
                await SynchronizeTestReportSectionsAsync(entity, userBioId);

                var fabricResult = await _internalApiService.GetFabricDetailsAsync(entity.JobId.ToString());
                var comboResult = await _internalApiService.GetOrderComboAsync(entity.JobId.ToString(), entity.JobNoId, entity.FabricId.ToString());

                return Result.Ok(MapToResponseDto(
                    entity,
                    fabricResult.IsSuccess ? fabricResult.Value : null,
                    comboResult.IsSuccess ? comboResult.Value : null));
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

                var fabricResult = await _internalApiService.GetFabricDetailsAsync(entity.JobId.ToString());
                var comboResult = await _internalApiService.GetOrderComboAsync(entity.JobId.ToString(), entity.JobNoId, entity.FabricId.ToString());

                return Result.Ok(MapToResponseDto(
                    entity,
                    fabricResult.IsSuccess ? fabricResult.Value : null,
                    comboResult.IsSuccess ? comboResult.Value : null,
                    false));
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

        private static TestRequestResponseDto MapToResponseDto(
            TestRequest entity,
            List<FabricDetailsDto>? fabricDetails,
            OrderComboResponseDto? comboDetails,
            bool isReportApproved = false)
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
                LevelId             = entity.LevelId,
                LevelName           = entity.Level?.LevelName ?? string.Empty,

                // Customer Details
                UserBioId           = entity.UserBioId,
                ApplicantId         = entity.ApplicantId,
                ApplicantName       = entity.Applicant?.ApplicantName ?? string.Empty,
                ContactPersonName   = entity.ContactPersonName,
                Address             = entity.Address,
                Email               = entity.Email,
                ContactNumber       = entity.ContactNumber,
                GarmentCareId       = entity.GarmentCareId,
                GarmentCareValue    = entity.GarmentCareValue,

                JobId               = entity.JobId,
                JobNoId             = entity.JobNoId,
                FabricId            = entity.FabricId,
                JobNo                = entity.JobNo,
                Brand                = entity.Brand,
                EndUse               = entity.EndUse,
                Counts               = entity.Counts,
                Dia                  = entity.Dia,
                Size                 = entity.Size,
                BuyingOffice         = entity.BuyingOffice,
                Lot                  = entity.Lot,
                Destination          = entity.Destination,
                Others               = entity.Others,
                ServiceTime          = entity.ServiceTime,
                RequireDate          = entity.RequireDate,
                RequireTime          = entity.RequireTime,
                ReceivedUserBioId   = entity.ReceivedUserBioId,
                ReceivedDate         = entity.ReceivedDate,

                // DB-stored fields
                PrintType           = entity.PrintType,
                PrintColor          = entity.PrintColor,
                FusingSpecification = entity.FusingSpecification,

                // Combined Internal API Objects
                FabricDetails       = fabricDetails ?? new List<FabricDetailsDto>(),
                Combos              = comboDetails?.Combos ?? new List<ComboDto>(),

                // Mapped helper fields from Internal API Header
                StyleNo             = header?.StyleNo,
                Buyer               = header?.Buyer,
                AgeGroup            = header?.AgeGroup,

                // Relationships
                WashCares = entity.WashCares.Select(w => new WashCareInstructionResponseDto
                {
                    WashCareInstructionId   = w.WashCareInstructionId,
                    GroupId                 = w.GroupId,
                    WashCareInstructionName = w.WashCareInstructionName
                }).ToList(),

                Tests = entity.Tests.Select(t => new TestResponseDto
                {
                    Id       = t.Id,
                    TestName = t.TestName,
                    Remarks  = t.Remarks
                }).ToList(),

                CustomerReviews = entity.CustomerReviews.Select(cr => new CustomerReviewResponseDto
                {
                    CustomerReviewId = cr.CustomerReviewId,
                    Review           = cr.Review,
                    Status           = cr.status
                }).ToList(),

                ColorFastnesses = entity.ColorFastnesses.Select(cf => new ColorFastnessResponseDto
                {
                    ColorFastnessId   = cf.ColorFastnessId,
                    ColorFastnessName = cf.ColorFastnessName
                }).ToList(),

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
