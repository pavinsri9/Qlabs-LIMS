using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Entity;
using Testing_Module.Models.Enums;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Interface;

namespace Testing_Module.Services.Implementation
{
    public class ReportService : IReportService
    {
        private readonly ITestReportRepository _reportRepository;
        private readonly IReportTemplateRepository _templateRepository;
        private readonly IInternalAPIService _internalApiService;
        private readonly AppDbContext _context;

        public ReportService(
            ITestReportRepository reportRepository,
            IReportTemplateRepository templateRepository,
            IInternalAPIService internalApiService,
            AppDbContext context)
        {
            _reportRepository = reportRepository;
            _templateRepository = templateRepository;
            _internalApiService = internalApiService;
            _context = context;
        }

        // ------------------------------------------------------------------ //
        //  GET REPORT BY BARCODE / TEST REQUEST ID (With Live ERP & Mapped Templates)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeAsync(string barCode)
        {
            return await GetReportByBarcodeOrRequestIdAsync(barCode, null);
        }

        private static async Task<Result<T>> SafeExecuteExternalCallAsync<T>(Func<Task<Result<T>>> action, string label)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                return Result.Fail<T>($"{label} failed: {ex.Message}");
            }
        }

        public async Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeOrRequestIdAsync(string? barCode, int? testRequestId, int? reportId = null, bool includeExternal = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(barCode) && (!testRequestId.HasValue || testRequestId.Value <= 0) && (!reportId.HasValue || reportId.Value <= 0))
                    return Result.Fail<TestReportDetailResponseDto>("Barcode, Test Request ID, or Report ID is required.");

                TestReport? existingReport = null;
                if (reportId.HasValue && reportId.Value > 0)
                {
                    existingReport = await _reportRepository.GetByIdWithDetailsAsync(reportId.Value);
                    if (existingReport == null)
                        return Result.Fail<TestReportDetailResponseDto>($"Test report with ID '{reportId.Value}' was not found.");

                    if (!testRequestId.HasValue || testRequestId.Value <= 0)
                        testRequestId = existingReport.TestRequestId;

                    if (string.IsNullOrWhiteSpace(barCode))
                        barCode = existingReport.BarCode;
                }

                // 1. Fetch TestRequest with relationships (AsNoTracking + AsSplitQuery for max read performance)
                var query = _context.TestRequests
                    .Include(tr => tr.Division)
                    .Include(tr => tr.SampleType)
                    .Include(tr => tr.TestStage)
                    .Include(tr => tr.TestStandard)
                    .Include(tr => tr.Level)
                    .Include(tr => tr.WashCares)
                    .Include(tr => tr.WashCareImages)
                    .Include(tr => tr.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                    .Where(tr => !tr.IsDelete)
                    .AsSplitQuery()
                    .AsNoTracking();

                TestRequest? testRequest = null;
                if (testRequestId.HasValue && testRequestId.Value > 0)
                {
                    testRequest = await query.FirstOrDefaultAsync(tr => tr.TestRequestId == testRequestId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(barCode))
                {
                    testRequest = await query.FirstOrDefaultAsync(tr => tr.BarCode == barCode);
                }

                if (testRequest == null)
                {
                    var identifier = testRequestId.HasValue && testRequestId.Value > 0 
                        ? $"test request ID '{testRequestId.Value}'" 
                        : $"barcode '{barCode}'";
                    return Result.Fail<TestReportDetailResponseDto>($"Test request with {identifier} was not found.");
                }

                // 2. Check for existing TestReport in Database if not already resolved by reportId
                if (existingReport == null)
                {
                    existingReport = await _reportRepository.GetByBarcodeOrRequestIdWithDetailsAsync(testRequest.BarCode, testRequest.TestRequestId);
                }

                var loc = existingReport?.LabLocation;
                if (loc == null && existingReport?.LabLocationId != null)
                {
                    loc = await _context.LabLocations
                        .AsNoTracking()
                        .FirstOrDefaultAsync(l => l.LabLocationId == existingReport.LabLocationId.Value && !l.IsDelete);
                }
                if (loc == null)
                {
                    loc = await _context.LabLocations
                        .AsNoTracking()
                        .FirstOrDefaultAsync(l => !l.IsDelete);
                }

                int createdBioId = existingReport?.CreatedBy ?? testRequest.UserBioId;
                int? checkedBioId = existingReport?.CheckedBy;
                int? approvedBioId = existingReport?.ApprovedBy;
                int? rejectedBioId = existingReport?.RejectedBy;

                // 3. Launch External / ERP Calls in Parallel only when includeExternal = true
                Result<List<FabricDetailsDto>> fabricResult = Result.Ok(new List<FabricDetailsDto>());
                Result<OrderComboResponseDto> comboResult = Result.Ok(new OrderComboResponseDto());
                Result<List<ConcernDetailsDto>> concernsResult = Result.Ok(new List<ConcernDetailsDto>());
                Result<List<ConcernAddressDto>> addressResult = Result.Ok(new List<ConcernAddressDto>());
                Result<List<WashCareImageItemDto>> washCareImagesResult = Result.Ok(new List<WashCareImageItemDto>());

                if (includeExternal)
                {
                    var fabricTask = testRequest.JobId > 0
                        ? SafeExecuteExternalCallAsync(() => _internalApiService.GetFabricDetailsAsync(testRequest.JobId.ToString()), "FabricDetails")
                        : Task.FromResult(Result.Ok(new List<FabricDetailsDto>()));

                    var comboTask = testRequest.JobId > 0 || !string.IsNullOrWhiteSpace(testRequest.JobNoId)
                        ? SafeExecuteExternalCallAsync(() => _internalApiService.GetOrderComboAsync(
                            testRequest.JobId > 0 ? testRequest.JobId.ToString() : string.Empty,
                            testRequest.JobNoId ?? string.Empty,
                            testRequest.FabricId > 0 ? testRequest.FabricId.ToString() : string.Empty), "OrderCombo")
                        : Task.FromResult(Result.Ok(new OrderComboResponseDto()));

                    var concernsTask = (loc != null && loc.ConcernId > 0)
                        ? SafeExecuteExternalCallAsync(() => _internalApiService.GetConcernDetailsAsync(), "ConcernDetails")
                        : Task.FromResult(Result.Ok(new List<ConcernDetailsDto>()));

                    var concernAddressTask = (loc != null && loc.ConcernId > 0 && loc.ConcernAddressId > 0)
                        ? SafeExecuteExternalCallAsync(() => _internalApiService.GetConcernAddressAsync(loc.ConcernId, loc.ConcernAddressId), "ConcernAddress")
                        : Task.FromResult(Result.Ok(new List<ConcernAddressDto>()));

                    var washCareImagesTask = !string.IsNullOrWhiteSpace(testRequest.JobNo)
                        ? SafeExecuteExternalCallAsync(() => _internalApiService.GetWashCareImagesByJobNoAsync(testRequest.JobNo), "WashCareImages")
                        : Task.FromResult(Result.Ok(new List<WashCareImageItemDto>()));

                    await Task.WhenAll(fabricTask, comboTask, concernsTask, concernAddressTask, washCareImagesTask);

                    fabricResult = await fabricTask;
                    comboResult = await comboTask;
                    concernsResult = await concernsTask;
                    addressResult = await concernAddressTask;
                    washCareImagesResult = await washCareImagesTask;
                }

                // Resolve CreatedBy, CheckedBy, ApprovedBy & RejectedBy in parallel HTTP + single SQL join query
                var bioIdList = new[] { createdBioId, checkedBioId ?? 0, approvedBioId ?? 0, rejectedBioId ?? 0 }
                    .Where(b => b > 0)
                    .Distinct()
                    .ToList();

                var userDisplayMap = await GetUserDisplayNamesAndRolesAsync(bioIdList, includeExternalNames: includeExternal);

                var createdByDisplay = userDisplayMap.TryGetValue(createdBioId, out var cd) ? cd : (createdBioId > 0 ? createdBioId.ToString() : null);
                var checkedByDisplay = checkedBioId.HasValue && userDisplayMap.TryGetValue(checkedBioId.Value, out var chd) ? chd : checkedBioId?.ToString();
                var approvedByDisplay = approvedBioId.HasValue && userDisplayMap.TryGetValue(approvedBioId.Value, out var ad) ? ad : approvedBioId?.ToString();
                var rejectedByDisplay = rejectedBioId.HasValue && userDisplayMap.TryGetValue(rejectedBioId.Value, out var rd) ? rd : rejectedBioId?.ToString();

                var fabricList = fabricResult.IsSuccess ? fabricResult.Value : null;
                var orderCombo = comboResult.IsSuccess ? comboResult.Value : null;

                // Match specific fabric details
                var matchedFabric = fabricList?.FirstOrDefault(f => f.FabricId == testRequest.FabricId)
                                    ?? fabricList?.FirstOrDefault();
                var jobHeader = orderCombo?.JobDetails?.FirstOrDefault();

                // 5. Construct Test Sections (from existing report or initialize from Test Templates)
                var sectionDtos = new List<ReportSectionDetailDto>();

                if (existingReport != null && (existingReport.Status == TestReportStatus.Approved || (existingReport.Sections != null && existingReport.Sections.Any(s => !s.IsDelete))))
                {
                    // Existing report has saved sections: preserve and return all sections, columns, rows, and cells
                    foreach (var section in existingReport.Sections.Where(s => !s.IsDelete).OrderBy(s => s.DisplayOrder))
                    {
                        var colDtos = section.Columns
                            .Where(c => !c.IsDelete)
                            .OrderBy(c => c.Sequence)
                            .Select(c => new ReportColumnDto(c.Id, c.Name, c.DataType.ToString(), c.FieldType.ToString(), c.Sequence))
                            .ToList();

                        var rowDtos = section.Rows
                            .Where(r => !r.IsDelete)
                            .OrderBy(r => r.Sequence)
                            .Select(r => new ReportRowDto(r.Id, r.Name, r.FieldType.ToString(), r.Sequence))
                            .ToList();

                        var cellDtos = section.Cells
                            .Where(c => !c.IsDelete)
                            .Select(c => new ReportCellDto(c.ReportRowId, c.ReportColumnId, c.Value))
                            .ToList();

                        sectionDtos.Add(new ReportSectionDetailDto(
                            section.Id,
                            section.TestId,
                            section.TestName,
                            section.TemplateId,
                            section.Description ?? section.TestMethod?.Description ?? section.Template?.Description,
                            colDtos,
                            rowDtos,
                            cellDtos,
                            section.Remarks ?? section.Template?.Note,
                            section.TestMethodId,
                            section.TestMethod?.TestMethodName,
                            section.TestMethod?.Description
                        ));
                    }
                }
                else
                {
                    // Draft, Pending, Reject or New Report: Reconcile with TestRequest.Tests as the source of truth
                    var activeTests = testRequest.Tests.Where(t => !t.IsDelete).ToList();
                    var existingSections = existingReport?.Sections.Where(s => !s.IsDelete).ToList() ?? new List<TestReportSection>();

                    // Fetch template columns/rows only on-demand for tests that actually lack saved sections
                    Dictionary<int, ReportTemplate>? templateMap = null;
                    var testsNeedingTemplate = activeTests.Where(t => 
                        existingSections.All(s => s.TestId != t.Id) || 
                        existingSections.Any(s => s.TestId == t.Id && !s.Columns.Any(c => !c.IsDelete) && !s.Rows.Any(r => !r.IsDelete)))
                        .Select(t => t.ReportTemplateId)
                        .Where(id => id.HasValue)
                        .Select(id => id!.Value)
                        .Distinct()
                        .ToList();

                    if (testsNeedingTemplate.Count > 0)
                    {
                        templateMap = await _context.ReportTemplates
                            .Include(tpl => tpl.Columns.Where(c => c.IsActive && !c.IsDelete))
                            .Include(tpl => tpl.Rows.Where(r => r.IsActive && !r.IsDelete))
                            .Where(tpl => testsNeedingTemplate.Contains(tpl.Id) && !tpl.IsDelete)
                            .AsNoTracking()
                            .ToDictionaryAsync(tpl => tpl.Id);
                    }

                    foreach (var test in activeTests)
                    {
                        var savedSection = existingSections.FirstOrDefault(s => s.TestId == test.Id);

                        if (savedSection != null)
                        {
                            // Use saved section data and values
                            var colDtos = savedSection.Columns
                                .Where(c => !c.IsDelete)
                                .OrderBy(c => c.Sequence)
                                .Select(c => new ReportColumnDto(c.Id, c.Name, c.DataType.ToString(), c.FieldType.ToString(), c.Sequence))
                                .ToList();

                            var rowDtos = savedSection.Rows
                                .Where(r => !r.IsDelete)
                                .OrderBy(r => r.Sequence)
                                .Select(r => new ReportRowDto(r.Id, r.Name, r.FieldType.ToString(), r.Sequence))
                                .ToList();

                            var cellDtos = savedSection.Cells
                                .Where(c => !c.IsDelete)
                                .Select(c => new ReportCellDto(c.ReportRowId, c.ReportColumnId, c.Value))
                                .ToList();

                            // If section exists but has no columns/rows yet, fall back to test template if available
                            var fallbackTemplate = (test.ReportTemplateId.HasValue && templateMap != null && templateMap.TryGetValue(test.ReportTemplateId.Value, out var tplFound))
                                ? tplFound
                                : test.ReportTemplate;

                            if (!colDtos.Any() && !rowDtos.Any() && fallbackTemplate != null)
                            {
                                colDtos = fallbackTemplate.Columns
                                    .Where(c => c.IsActive && !c.IsDelete)
                                    .OrderBy(c => c.Sequence)
                                    .Select(c => new ReportColumnDto(c.Id, c.Name, c.DataType.ToString(), FieldType.Primary.ToString(), c.Sequence))
                                    .ToList();

                                rowDtos = fallbackTemplate.Rows
                                    .Where(r => r.IsActive && !r.IsDelete)
                                    .OrderBy(r => r.Sequence)
                                    .Select(r => new ReportRowDto(r.Id, r.Name, FieldType.Primary.ToString(), r.Sequence))
                                    .ToList();
                            }

                            sectionDtos.Add(new ReportSectionDetailDto(
                                savedSection.Id,
                                savedSection.TestId,
                                savedSection.TestName,
                                savedSection.TemplateId ?? test.ReportTemplateId,
                                savedSection.Description ?? savedSection.TestMethod?.Description ?? savedSection.Template?.Description ?? test.ReportTemplate?.Description,
                                colDtos,
                                rowDtos,
                                cellDtos,
                                savedSection.Remarks ?? savedSection.Template?.Note ?? test.ReportTemplate?.Note,
                                savedSection.TestMethodId,
                                savedSection.TestMethod?.TestMethodName,
                                savedSection.TestMethod?.Description
                            ));
                        }
                        else
                        {
                            // Newly added test in TestRequest: initialize section from template
                            var template = (test.ReportTemplateId.HasValue && templateMap != null && templateMap.TryGetValue(test.ReportTemplateId.Value, out var tplNew))
                                ? tplNew
                                : test.ReportTemplate;
                            var colDtos = new List<ReportColumnDto>();
                            var rowDtos = new List<ReportRowDto>();
                            var cellDtos = new List<ReportCellDto>();

                            if (template != null)
                            {
                                colDtos = template.Columns
                                    .Where(c => c.IsActive && !c.IsDelete)
                                    .OrderBy(c => c.Sequence)
                                    .Select(c => new ReportColumnDto(c.Id, c.Name, c.DataType.ToString(), FieldType.Primary.ToString(), c.Sequence))
                                    .ToList();

                                rowDtos = template.Rows
                                    .Where(r => r.IsActive && !r.IsDelete)
                                    .OrderBy(r => r.Sequence)
                                    .Select(r => new ReportRowDto(r.Id, r.Name, FieldType.Primary.ToString(), r.Sequence))
                                    .ToList();
                            }

                            sectionDtos.Add(new ReportSectionDetailDto(
                                null,
                                test.Id,
                                test.TestName,
                                template?.Id,
                                template?.Description,
                                colDtos,
                                rowDtos,
                                cellDtos,
                                template?.Note,
                                null,
                                null,
                                null
                            ));
                        }
                    }
                }

                // 6. Build Sample Details
                var externalWashCareList = washCareImagesResult.IsSuccess ? washCareImagesResult.Value : null;
                var reportWashCareImages = testRequest.WashCareImages?.Select(img =>
                {
                    var matched = externalWashCareList?.FirstOrDefault(x =>
                        string.Equals(x.ImageFileName, img.ImageFileName, StringComparison.OrdinalIgnoreCase));
                    return new ReportWashCareImageDto(
                        img.ImageFileName,
                        matched?.WashCareGroup,
                        matched?.Instruction
                    );
                }).ToList();

                var sampleDetailsDto = new ReportSampleDetailsDto(
                    testRequest.JobNo,
                    jobHeader?.StyleNo,
                    jobHeader?.Buyer,
                    jobHeader?.AgeGroup,
                    orderCombo?.Combos ?? new List<ComboDto>(),
                    matchedFabric?.Gsm,
                    matchedFabric?.IsType,
                    matchedFabric?.FabricFullName,
                    matchedFabric?.Yarn ?? matchedFabric?.FabricYarn,
                    matchedFabric?.Ratio,
                    testRequest.PrintTypeNav?.PrintTyp,
                    testRequest.WashCares.Select(w => new ReportWashCareDto(
                        w.GroupId,
                        w.WashCareInstructionId,
                        w.WashCareInstructionName
                    )).ToList(),
                    testRequest.SampleType?.SampleName,
                    jobHeader?.OrderNo,
                    testRequest.SampleColor,
                    testRequest.SampleDescription,
                    testRequest.DcNo,
                    testRequest.Dia,
                    testRequest.Lot,
                    reportWashCareImages
                );

                // 7. Build Test Info & Test Summary
                var testInfoDto = new ReportTestInfoDto(
                    testRequest.TestStandard?.TestStandardName,
                    testRequest.TestStage?.Name ?? "GARMENT",
                    testRequest.NumberOfWashes,
                    testRequest.WashLaunderingTemperature,
                    testRequest.FusingTemperature,
                    testRequest.FusingDuration,
                    testRequest.FusingPressure,
                    testRequest.FusingMachineNo
                );

                var receivedDate = testRequest.ReceivedDate;
                var approvedDate = existingReport?.ApprovedDate;
                string testPeriod = approvedDate.HasValue
                    ? $"{receivedDate:dd/MM/yyyy} to {approvedDate.Value:dd/MM/yyyy}"
                    : $"In Progress (Received: {receivedDate:dd/MM/yyyy})";

                var testSummaryDto = new ReportTestSummaryDto(
                    receivedDate,
                    approvedDate,
                    testPeriod,
                    testRequest.TestStage?.Name ?? "GARMENT"
                );

                // 8. Assemble Full Response
                var status = existingReport?.Status ?? TestReportStatus.Draft;

                LabLocationDto? labLocationDto = null;
                if (loc != null)
                {
                    string? concernName = null;
                    if (concernsResult.IsSuccess && concernsResult.Value != null)
                    {
                        var match = concernsResult.Value.FirstOrDefault(c => c.ConcernId == loc.ConcernId);
                        if (match != null)
                        {
                            concernName = !string.IsNullOrWhiteSpace(match.ConcernName)
                                ? match.ConcernName
                                : match.DisplayName;
                        }
                    }

                    string? concernAddress = null;
                    if (addressResult.IsSuccess && addressResult.Value != null)
                    {
                        var match = addressResult.Value.FirstOrDefault(a => a.AddressId == loc.ConcernAddressId)
                                    ?? addressResult.Value.FirstOrDefault();
                        if (match != null)
                        {
                            concernAddress = match.FullAddress;
                        }
                    }

                    labLocationDto = new LabLocationDto(
                        loc.LabLocationId,
                        loc.LabName,
                        loc.ShortCode,
                        loc.ConcernId,
                        concernName,
                        loc.ConcernAddressId,
                        concernAddress,
                        loc.Email,
                        loc.Phone,
                        loc.Mobile,
                        loc.Fax
                    );
                }

                // Resolve TestMethod Details
                TestMethodSummaryDto? testMethodDto = null;
                var method = existingReport?.TestMethod;
                if (method == null && existingReport?.TestMethodId != null)
                {
                    method = await _context.TestMethods
                        .AsNoTracking()
                        .Include(tm => tm.TestStandard)
                        .FirstOrDefaultAsync(m => m.TestMethodId == existingReport.TestMethodId.Value && !m.IsDelete);
                }

                if (method != null)
                {
                    testMethodDto = new TestMethodSummaryDto(
                        method.TestMethodId,
                        method.TestMethodName,
                        method.TestStandardId,
                        method.TestStandard?.TestStandardName,
                        method.Description
                    );
                }

                // Use resolved "Username - RoleName" display strings
                string? createdByName  = createdByDisplay;
                string? checkedByName  = checkedByDisplay;
                string? approvedByName = approvedByDisplay;
                string? rejectedByName = rejectedByDisplay;

                var baseReportNo = testRequest.TestReportNo;
                var displayReportNo = existingReport != null && existingReport.IsRevision
                    ? $"{baseReportNo}{existingReport.RevisionSuffix ?? "A"}"
                    : baseReportNo;

                var dynamicSampleDetailsDtos = existingReport?.SampleDetails?
                    .Where(sd => !sd.IsDelete)
                    .OrderBy(sd => sd.DisplayOrder)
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
                    .ToList();

                var response = new TestReportDetailResponseDto(
                    existingReport?.Id,
                    testRequest.TestRequestId,
                    testRequest.BarCode,
                    displayReportNo,
                    status,
                    status.ToString(),
                    labLocationDto,
                    testMethodDto,
                    new ReportCustomerDetailsDto(testRequest.Division?.Name, testRequest.ContactPersonName),
                    sampleDetailsDto,
                    testSummaryDto,
                    createdByName,
                    checkedByName,
                    existingReport?.CheckedDate,
                    approvedByName,
                    existingReport?.ApprovedDate,
                    rejectedByName,
                    existingReport?.RejectedDate,
                    sectionDtos,
                    testRequest.ServiceTime,
                    testRequest.ServiceTime == 1 ? "express" : testRequest.ServiceTime == 2 ? "emergency" : "regular",
                    testInfoDto,
                    existingReport?.IsRevision ?? false,
                    existingReport?.OriginalReportId,
                    existingReport?.OriginalReport?.TestRequest?.TestReportNo,
                    existingReport?.RevisionSuffix,
                    dynamicSampleDetailsDtos
                );

                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error loading report by barcode: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET EXTERNAL ERP ENRICHMENT ONLY (Lazy-loaded after fast report grid)
        // ------------------------------------------------------------------ //
        public async Task<Result<ReportExternalDetailsDto>> GetReportExternalDetailsAsync(string? barCode, int? testRequestId, int? reportId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(barCode) && (!testRequestId.HasValue || testRequestId.Value <= 0) && (!reportId.HasValue || reportId.Value <= 0))
                    return Result.Fail<ReportExternalDetailsDto>("Barcode, Test Request ID, or Report ID is required.");

                int? resolvedReportId = reportId;
                int? reportLabLocationId = null;
                int? reportCreatedBy = null;
                int? reportCheckedBy = null;
                int? reportApprovedBy = null;
                int? reportRejectedBy = null;

                if (reportId.HasValue && reportId.Value > 0)
                {
                    var repInfo = await _context.TestReports
                        .AsNoTracking()
                        .Where(r => r.Id == reportId.Value && !r.IsDelete)
                        .Select(r => new
                        {
                            r.Id,
                            r.TestRequestId,
                            r.BarCode,
                            r.LabLocationId,
                            r.CreatedBy,
                            r.CheckedBy,
                            r.ApprovedBy,
                            r.RejectedBy
                        })
                        .FirstOrDefaultAsync();

                    if (repInfo == null)
                        return Result.Fail<ReportExternalDetailsDto>($"Test report with ID '{reportId.Value}' was not found.");

                    resolvedReportId = repInfo.Id;
                    reportLabLocationId = repInfo.LabLocationId;
                    reportCreatedBy = repInfo.CreatedBy;
                    reportCheckedBy = repInfo.CheckedBy;
                    reportApprovedBy = repInfo.ApprovedBy;
                    reportRejectedBy = repInfo.RejectedBy;

                    if (!testRequestId.HasValue || testRequestId.Value <= 0)
                        testRequestId = repInfo.TestRequestId;

                    if (string.IsNullOrWhiteSpace(barCode))
                        barCode = repInfo.BarCode;
                }

                var reqQuery = _context.TestRequests
                    .AsNoTracking()
                    .Where(tr => !tr.IsDelete);

                var reqInfo = (testRequestId.HasValue && testRequestId.Value > 0)
                    ? await reqQuery
                        .Where(tr => tr.TestRequestId == testRequestId.Value)
                        .Select(tr => new
                        {
                            tr.TestRequestId,
                            tr.BarCode,
                            tr.JobId,
                            tr.JobNoId,
                            tr.FabricId,
                            tr.JobNo,
                            tr.ApplicantBioId,
                            WashCareImageFileNames = tr.WashCareImages.Select(img => img.ImageFileName).ToList()
                        })
                        .FirstOrDefaultAsync()
                    : await reqQuery
                        .Where(tr => tr.BarCode == barCode)
                        .Select(tr => new
                        {
                            tr.TestRequestId,
                            tr.BarCode,
                            tr.JobId,
                            tr.JobNoId,
                            tr.FabricId,
                            tr.JobNo,
                            tr.ApplicantBioId,
                            WashCareImageFileNames = tr.WashCareImages.Select(img => img.ImageFileName).ToList()
                        })
                        .FirstOrDefaultAsync();

                if (reqInfo == null)
                    return Result.Fail<ReportExternalDetailsDto>("Test request was not found.");

                if (!resolvedReportId.HasValue)
                {
                    var repInfo = await _context.TestReports
                        .AsNoTracking()
                        .Where(r => !r.IsDelete && (r.TestRequestId == reqInfo.TestRequestId || r.BarCode == reqInfo.BarCode))
                        .Select(r => new
                        {
                            r.Id,
                            r.LabLocationId,
                            r.CreatedBy,
                            r.CheckedBy,
                            r.ApprovedBy,
                            r.RejectedBy
                        })
                        .FirstOrDefaultAsync();

                    if (repInfo != null)
                    {
                        resolvedReportId = repInfo.Id;
                        reportLabLocationId = repInfo.LabLocationId;
                        reportCreatedBy = repInfo.CreatedBy;
                        reportCheckedBy = repInfo.CheckedBy;
                        reportApprovedBy = repInfo.ApprovedBy;
                        reportRejectedBy = repInfo.RejectedBy;
                    }
                }

                LabLocation? loc = null;
                if (reportLabLocationId.HasValue)
                {
                    loc = await _context.LabLocations
                        .AsNoTracking()
                        .FirstOrDefaultAsync(l => l.LabLocationId == reportLabLocationId.Value && !l.IsDelete);
                }
                if (loc == null)
                {
                    loc = await _context.LabLocations
                        .AsNoTracking()
                        .FirstOrDefaultAsync(l => !l.IsDelete);
                }

                int createdBioId = reportCreatedBy ?? reqInfo.ApplicantBioId;
                int? checkedBioId = reportCheckedBy;
                int? approvedBioId = reportApprovedBy;
                int? rejectedBioId = reportRejectedBy;

                var bioIdList = new[] { createdBioId, checkedBioId ?? 0, approvedBioId ?? 0, rejectedBioId ?? 0 }
                    .Where(b => b > 0)
                    .Distinct()
                    .ToList();

                // Execute every InternalAPIService call individually & safely in parallel
                var fabricTask = reqInfo.JobId > 0
                    ? SafeExecuteExternalCallAsync(() => _internalApiService.GetFabricDetailsAsync(reqInfo.JobId.ToString()), "FabricDetails")
                    : Task.FromResult(Result.Ok(new List<FabricDetailsDto>()));

                var comboTask = reqInfo.JobId > 0 || !string.IsNullOrWhiteSpace(reqInfo.JobNoId)
                    ? SafeExecuteExternalCallAsync(() => _internalApiService.GetOrderComboAsync(
                        reqInfo.JobId > 0 ? reqInfo.JobId.ToString() : string.Empty,
                        reqInfo.JobNoId ?? string.Empty,
                        reqInfo.FabricId > 0 ? reqInfo.FabricId.ToString() : string.Empty), "OrderCombo")
                    : Task.FromResult(Result.Ok(new OrderComboResponseDto()));

                var concernsTask = (loc != null && loc.ConcernId > 0)
                    ? SafeExecuteExternalCallAsync(() => _internalApiService.GetConcernDetailsAsync(), "ConcernDetails")
                    : Task.FromResult(Result.Ok(new List<ConcernDetailsDto>()));

                var concernAddressTask = (loc != null && loc.ConcernId > 0 && loc.ConcernAddressId > 0)
                    ? SafeExecuteExternalCallAsync(() => _internalApiService.GetConcernAddressAsync(loc.ConcernId, loc.ConcernAddressId), "ConcernAddress")
                    : Task.FromResult(Result.Ok(new List<ConcernAddressDto>()));

                var washCareImagesTask = !string.IsNullOrWhiteSpace(reqInfo.JobNo) && reqInfo.WashCareImageFileNames.Count > 0
                    ? SafeExecuteExternalCallAsync(() => _internalApiService.GetWashCareImagesByJobNoAsync(reqInfo.JobNo), "WashCareImages")
                    : Task.FromResult(Result.Ok(new List<WashCareImageItemDto>()));

                var userDisplayTask = GetUserDisplayNamesAndRolesAsync(bioIdList, includeExternalNames: true);

                await Task.WhenAll(fabricTask, comboTask, concernsTask, concernAddressTask, washCareImagesTask, userDisplayTask);

                var fabricResult = await fabricTask;
                var comboResult = await comboTask;
                var concernsResult = await concernsTask;
                var addressResult = await concernAddressTask;
                var washCareImagesResult = await washCareImagesTask;
                var userDisplayMap = await userDisplayTask;

                var fabricList = fabricResult.IsSuccess ? fabricResult.Value : null;
                var orderCombo = comboResult.IsSuccess ? comboResult.Value : null;
                var matchedFabric = fabricList?.FirstOrDefault(f => f.FabricId == reqInfo.FabricId)
                                    ?? fabricList?.FirstOrDefault();
                var jobHeader = orderCombo?.JobDetails?.FirstOrDefault();

                var externalWashCareList = washCareImagesResult.IsSuccess ? washCareImagesResult.Value : null;
                var reportWashCareImages = reqInfo.WashCareImageFileNames.Select(fileName =>
                {
                    var matched = externalWashCareList?.FirstOrDefault(x =>
                        string.Equals(x.ImageFileName, fileName, StringComparison.OrdinalIgnoreCase));
                    return new ReportWashCareImageDto(
                        fileName,
                        matched?.WashCareGroup,
                        matched?.Instruction
                    );
                }).ToList();

                string? concernName = null;
                if (loc != null && concernsResult.IsSuccess && concernsResult.Value != null)
                {
                    var match = concernsResult.Value.FirstOrDefault(c => c.ConcernId == loc.ConcernId);
                    if (match != null)
                    {
                        concernName = !string.IsNullOrWhiteSpace(match.ConcernName)
                            ? match.ConcernName
                            : match.DisplayName;
                    }
                }

                string? concernAddress = null;
                if (loc != null && addressResult.IsSuccess && addressResult.Value != null)
                {
                    var match = addressResult.Value.FirstOrDefault(a => a.AddressId == loc.ConcernAddressId)
                                ?? addressResult.Value.FirstOrDefault();
                    if (match != null)
                    {
                        concernAddress = match.FullAddress;
                    }
                }

                var createdByDisplay = userDisplayMap.TryGetValue(createdBioId, out var cd) ? cd : (createdBioId > 0 ? createdBioId.ToString() : null);
                var checkedByDisplay = checkedBioId.HasValue && userDisplayMap.TryGetValue(checkedBioId.Value, out var chd) ? chd : checkedBioId?.ToString();
                var approvedByDisplay = approvedBioId.HasValue && userDisplayMap.TryGetValue(approvedBioId.Value, out var ad) ? ad : approvedBioId?.ToString();
                var rejectedByDisplay = rejectedBioId.HasValue && userDisplayMap.TryGetValue(rejectedBioId.Value, out var rd) ? rd : rejectedBioId?.ToString();

                return Result.Ok(new ReportExternalDetailsDto(
                    reqInfo.TestRequestId,
                    resolvedReportId,
                    jobHeader?.StyleNo,
                    jobHeader?.Buyer,
                    jobHeader?.AgeGroup,
                    orderCombo?.Combos ?? new List<ComboDto>(),
                    matchedFabric?.Gsm,
                    matchedFabric?.IsType,
                    matchedFabric?.FabricFullName,
                    matchedFabric?.Yarn ?? matchedFabric?.FabricYarn,
                    matchedFabric?.Ratio,
                    jobHeader?.OrderNo,
                    reportWashCareImages,
                    concernName,
                    concernAddress,
                    createdByDisplay,
                    checkedByDisplay,
                    approvedByDisplay,
                    rejectedByDisplay
                ));
            }
            catch (Exception ex)
            {
                return Result.Fail<ReportExternalDetailsDto>($"Error loading external sample details: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SAVE OR SUBMIT REPORT (Draft = 0, Pending = 1)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> SaveOrSubmitReportAsync(CreateOrUpdateTestReportRequestDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.BarCode))
                    return Result.Fail<TestReportDetailResponseDto>("Barcode is required.");

                var testRequest = await _context.TestRequests
                    .Include(tr => tr.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Columns)
                    .Include(tr => tr.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Rows)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(tr => tr.BarCode == dto.BarCode && !tr.IsDelete);

                if (testRequest == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test request with barcode '{dto.BarCode}' was not found.");

                TestReport? existingReport = null;
                if (dto.ReportId.HasValue && dto.ReportId.Value > 0)
                {
                    existingReport = await _context.TestReports
                        .Include(r => r.LabLocation)
                        .Include(r => r.TestMethod)
                        .Include(r => r.Sections)
                            .ThenInclude(s => s.Columns)
                        .Include(r => r.Sections)
                            .ThenInclude(s => s.Rows)
                        .Include(r => r.Sections)
                            .ThenInclude(s => s.Cells)
                        .FirstOrDefaultAsync(r => r.Id == dto.ReportId.Value && !r.IsDelete);
                }
                else if (dto.IsRevision.HasValue && dto.IsRevision.Value)
                {
                    existingReport = await _reportRepository.GetByBarcodeOrRequestIdWithDetailsAsync(dto.BarCode, testRequest.TestRequestId, trackChanges: true, isRevision: true);
                }
                else
                {
                    existingReport = await _reportRepository.GetByBarcodeOrRequestIdWithDetailsAsync(dto.BarCode, testRequest.TestRequestId, trackChanges: true, isRevision: false);
                }

                // Restriction: Approved reports cannot be edited. Only Draft, Pending, or Rejected reports can be edited.
                if (existingReport != null && existingReport.Status == TestReportStatus.Approved)
                {
                    return Result.Fail<TestReportDetailResponseDto>("Approved test reports cannot be edited or modified. Only Draft, Pending, or Rejected reports can be edited.");
                }

                // Prevent creating an empty Test Report record when no test data, method, description, or remark was entered
                if (existingReport == null)
                {
                    var hasAnySectionData = dto.Sections != null && dto.Sections.Any(s =>
                        (s.Cells != null && s.Cells.Any(c => !string.IsNullOrWhiteSpace(c.Value))) ||
                        !string.IsNullOrWhiteSpace(s.Remarks) ||
                        !string.IsNullOrWhiteSpace(s.Description) ||
                        (s.TestMethodId.HasValue && s.TestMethodId.Value > 0));

                    var hasHeaderData = !string.IsNullOrWhiteSpace(dto.Remarks) ||
                                        (dto.TestMethodId.HasValue && dto.TestMethodId.Value > 0);

                    if (!hasAnySectionData && !hasHeaderData)
                    {
                        return Result.Fail<TestReportDetailResponseDto>(
                            "Please enter at least one test result value, test method, description, or remark before saving.");
                    }
                }

                TestReport report;

                if (existingReport == null)
                {
                    report = new TestReport
                    {
                        TestRequestId = testRequest.TestRequestId,
                        BarCode       = dto.BarCode,
                        LabLocationId = dto.LabLocationId,
                        TestMethodId  = dto.TestMethodId,
                        Status        = dto.Status,
                        Remarks       = dto.Remarks,
                        CreatedBy     = userBioId,
                        CreatedDate   = DateTime.UtcNow,
                        UpdateDate    = DateTime.UtcNow
                    };
                    await _context.TestReports.AddAsync(report);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    report = existingReport;
                    if (dto.LabLocationId.HasValue && dto.LabLocationId.Value > 0)
                    {
                        report.LabLocationId = dto.LabLocationId.Value;
                    }
                    if (dto.TestMethodId.HasValue)
                    {
                        report.TestMethodId = dto.TestMethodId.Value > 0 ? dto.TestMethodId.Value : null;
                    }
                    report.Status        = dto.Status;
                    if (dto.Remarks != null)
                    {
                        report.Remarks = dto.Remarks;
                    }
                    report.UpdatedBy     = userBioId;
                    report.UpdateDate    = DateTime.UtcNow;
                }

                // Soft-delete sections whose test was removed from TestRequest
                var activeTestIds = testRequest.Tests.Where(t => !t.IsDelete).Select(t => t.Id).ToHashSet();
                foreach (var sec in report.Sections.Where(s => !s.IsDelete))
                {
                    if (!activeTestIds.Contains(sec.TestId))
                    {
                        sec.IsDelete = true;
                        sec.UpdateDate = DateTime.UtcNow;
                        sec.UpdatedBy = userBioId;
                    }
                }

                // Process Sections and Cells
                if (dto.Sections != null && dto.Sections.Any())
                {
                    int order = 1;
                    foreach (var sectionDto in dto.Sections)
                    {
                        var section = report.Sections.FirstOrDefault(s => s.TestId == sectionDto.TestId);
                        var testEntity = testRequest.Tests.FirstOrDefault(t => t.Id == sectionDto.TestId);
                        
                        // Resolve Template: from testEntity or from sectionDto.TemplateId
                        var templateId = sectionDto.TemplateId ?? testEntity?.ReportTemplateId;
                        ReportTemplate? template = testEntity?.ReportTemplate;

                        if (template == null && templateId.HasValue)
                        {
                            template = await _context.ReportTemplates
                                .Include(t => t.Columns)
                                .Include(t => t.Rows)
                                .FirstOrDefaultAsync(t => t.Id == templateId.Value && !t.IsDelete);
                        }

                        if (section == null)
                        {
                            section = new TestReportSection
                            {
                                TestReportId         = report.Id,
                                TestId               = sectionDto.TestId,
                                TemplateId           = template?.Id ?? templateId,
                                TemplateVersionUsed  = template?.Version ?? 1,
                                TestMethodId         = sectionDto.TestMethodId.HasValue && sectionDto.TestMethodId.Value > 0 ? sectionDto.TestMethodId.Value : null,
                                TestName             = testEntity?.TestName ?? "Test",
                                Description          = sectionDto.Description ?? template?.Description,
                                Remarks              = sectionDto.Remarks ?? template?.Note,
                                DisplayOrder         = order++,
                                CreatedBy            = userBioId,
                                CreatedDate          = DateTime.UtcNow,
                                UpdateDate           = DateTime.UtcNow
                            };

                            // Clone columns from template if template exists
                            if (template != null && template.Columns.Any())
                            {
                                section.Columns = template.Columns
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

                            // Clone rows from template if template exists
                            if (template != null && template.Rows.Any())
                            {
                                section.Rows = template.Rows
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

                            _context.TestReportSections.Add(section);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            if (sectionDto.TestMethodId.HasValue)
                            {
                                section.TestMethodId = sectionDto.TestMethodId.Value > 0 ? sectionDto.TestMethodId.Value : null;
                                section.UpdateDate = DateTime.UtcNow;
                            }

                            if (sectionDto.Remarks != null)
                            {
                                section.Remarks = sectionDto.Remarks;
                                section.UpdateDate = DateTime.UtcNow;
                            }

                            if (sectionDto.Description != null)
                            {
                                section.Description = sectionDto.Description;
                                section.UpdateDate = DateTime.UtcNow;
                            }

                            // If section already exists but has no columns/rows, populate from template
                            if (!section.Columns.Any(c => !c.IsDelete) && template != null && template.Columns.Any())
                            {
                                foreach (var c in template.Columns.Where(c => c.IsActive && !c.IsDelete).OrderBy(c => c.Sequence))
                                {
                                    section.Columns.Add(new ReportColumn
                                    {
                                        TestReportSectionId    = section.Id,
                                        Name                   = c.Name,
                                        DataType               = c.DataType,
                                        Sequence               = c.Sequence,
                                        FieldType              = FieldType.Primary,
                                        SourceTemplateColumnId = c.Id,
                                        CreatedBy              = userBioId,
                                        CreatedDate            = DateTime.UtcNow
                                    });
                                }
                            }

                            if (!section.Rows.Any(r => !r.IsDelete) && template != null && template.Rows.Any())
                            {
                                foreach (var r in template.Rows.Where(r => r.IsActive && !r.IsDelete).OrderBy(r => r.Sequence))
                                {
                                    section.Rows.Add(new ReportRow
                                    {
                                        TestReportSectionId = section.Id,
                                        Name                = r.Name,
                                        Sequence            = r.Sequence,
                                        FieldType           = FieldType.Primary,
                                        SourceTemplateRowId = r.Id,
                                        CreatedBy           = userBioId,
                                        CreatedDate         = DateTime.UtcNow
                                    });
                                }
                            }

                            await _context.SaveChangesAsync();
                        }

                        // Upsert Cells for this Section
                        if (sectionDto.Cells != null && sectionDto.Cells.Any())
                        {
                            var activeRows = section.Rows.Where(r => !r.IsDelete).ToList();
                            var activeCols = section.Columns.Where(c => !c.IsDelete).ToList();

                            foreach (var cellItem in sectionDto.Cells)
                            {
                                // Resolve target row by ReportRowId or SourceTemplateRowId or Sequence
                                var targetRow = activeRows.FirstOrDefault(r => r.Id == cellItem.RowId)
                                             ?? activeRows.FirstOrDefault(r => r.SourceTemplateRowId == cellItem.RowId)
                                             ?? activeRows.FirstOrDefault(r => r.Sequence == cellItem.RowId);

                                // Resolve target column by ReportColumnId or SourceTemplateColumnId or Sequence
                                var targetCol = activeCols.FirstOrDefault(c => c.Id == cellItem.ColumnId)
                                             ?? activeCols.FirstOrDefault(c => c.SourceTemplateColumnId == cellItem.ColumnId)
                                             ?? activeCols.FirstOrDefault(c => c.Sequence == cellItem.ColumnId);

                                if (targetRow == null || targetCol == null)
                                    continue; // Skip cell if row or column does not exist in section

                                var existingCell = section.Cells.FirstOrDefault(c =>
                                    c.ReportRowId == targetRow.Id && c.ReportColumnId == targetCol.Id && !c.IsDelete);

                                if (existingCell != null)
                                {
                                    existingCell.Value      = cellItem.Value;
                                    existingCell.UpdatedBy  = userBioId;
                                    existingCell.UpdateDate = DateTime.UtcNow;
                                }
                                else if (!string.IsNullOrWhiteSpace(cellItem.Value))
                                {
                                    section.Cells.Add(new ReportCell
                                    {
                                        TestReportSectionId = section.Id,
                                        ReportRowId         = targetRow.Id,
                                        ReportColumnId      = targetCol.Id,
                                        Value               = cellItem.Value,
                                        CreatedBy           = userBioId,
                                        CreatedDate         = DateTime.UtcNow
                                    });
                                }
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();
                // Return exact report by ID to preserve revision status
                return await GetReportByIdAsync(report.Id);
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException?.Message;
                var detailedError = string.IsNullOrWhiteSpace(innerMsg) ? ex.Message : $"{ex.Message} -> {innerMsg}";
                return Result.Fail<TestReportDetailResponseDto>($"Error saving report: {detailedError}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET REPORT BY ID
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> GetReportByIdAsync(int id, bool includeExternal = true)
        {
            var report = await _reportRepository.GetByIdAsync(id);
            if (report == null)
                return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

            return await GetReportByBarcodeOrRequestIdAsync(report.BarCode, report.TestRequestId, report.Id, includeExternal);
        }

        // ------------------------------------------------------------------ //
        //  GET REPORT FOR PRINT (Dedicated Print Service - TEST_RESULT:PRINT)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> GetReportForPrintAsync(int id)
        {
            var report = await _reportRepository.GetByIdAsync(id);
            if (report == null)
                return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

            if (report.Status != TestReportStatus.Approved)
                return Result.Fail<TestReportDetailResponseDto>("This test report can only be printed after it is approved.");

            return await GetReportByBarcodeOrRequestIdAsync(report.BarCode, report.TestRequestId, report.Id);
        }

        public async Task<Result<TestReportDetailResponseDto>> GetReportForPrintByBarcodeOrRequestIdAsync(string? barCode, int? testRequestId)
        {
            var result = await GetReportByBarcodeOrRequestIdAsync(barCode, testRequestId);
            if (result.IsFailed)
                return result;

            if (result.Value.Status != TestReportStatus.Approved)
                return Result.Fail<TestReportDetailResponseDto>("This test report can only be printed after it is approved.");

            return result;
        }

        // ------------------------------------------------------------------ //
        //  CHECK REPORT (Individual Action Workflow - TEST_RESULT:CHECK)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> CheckReportAsync(int id, CheckTestReportDto? dto, int userBioId)
        {
            try
            {
                var report = await _reportRepository.GetByIdAsync(id);
                if (report == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

                if (report.Status == TestReportStatus.Approved)
                    return Result.Fail<TestReportDetailResponseDto>("Approved test reports cannot be modified.");

                report.Status       = TestReportStatus.PendingApproval;
                report.CheckedBy    = userBioId;
                report.CheckedDate  = DateTime.UtcNow;
                report.UpdatedBy    = userBioId;
                report.UpdateDate   = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(dto?.Remarks))
                    report.Remarks = dto.Remarks;

                await _reportRepository.UpdateAsync(report);
                return await GetReportByIdAsync(report.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error checking report: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  APPROVE REPORT (Individual Action Workflow)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> ApproveReportAsync(int id, ApproveTestReportDto? dto, int userBioId)
        {
            try
            {
                var report = await _reportRepository.GetByIdAsync(id);
                if (report == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

                report.Status       = TestReportStatus.Approved;
                report.ApprovedBy   = userBioId;
                report.ApprovedDate = DateTime.UtcNow;
                report.UpdatedBy    = userBioId;
                report.UpdateDate   = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(dto?.Remarks))
                    report.Remarks = dto.Remarks;

                await _reportRepository.UpdateAsync(report);
                return await GetReportByIdAsync(report.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error approving report: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE REPORT STATUS (Approve / Reject Workflow)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> UpdateReportStatusAsync(int id, UpdateTestReportStatusDto dto, int userBioId)
        {
            if (dto.Status == TestReportStatus.Approved)
            {
                return await ApproveReportAsync(id, new ApproveTestReportDto(dto.Remarks), userBioId);
            }
            else if (dto.Status == TestReportStatus.Reject)
            {
                return await RejectReportAsync(id, new RejectTestReportDto(dto.Remarks), userBioId);
            }
            else if (dto.Status == TestReportStatus.PendingApproval)
            {
                return await CheckReportAsync(id, new CheckTestReportDto(dto.Remarks), userBioId);
            }

            try
            {
                var report = await _reportRepository.GetByIdAsync(id);
                if (report == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

                report.Status     = dto.Status;
                report.UpdatedBy  = userBioId;
                report.UpdateDate = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(dto.Remarks))
                    report.Remarks = dto.Remarks;

                await _reportRepository.UpdateAsync(report);
                return await GetReportByIdAsync(report.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error updating report status: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  REJECT REPORT (Individual Action Workflow)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> RejectReportAsync(int id, RejectTestReportDto? dto, int userBioId)
        {
            try
            {
                var report = await _reportRepository.GetByIdAsync(id);
                if (report == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

                report.Status       = TestReportStatus.Reject;
                report.RejectedBy   = userBioId;
                report.RejectedDate = DateTime.UtcNow;
                report.UpdatedBy    = userBioId;
                report.UpdateDate   = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(dto?.Remarks))
                    report.Remarks = dto.Remarks;

                await _reportRepository.UpdateAsync(report);
                return await GetReportByIdAsync(report.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error rejecting report: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL REPORTS LIST
        // ------------------------------------------------------------------ //
        public async Task<Result<List<ReportSummaryDto>>> GetReportsAsync(int? status = null, int? labLocationId = null)
        {
            try
            {
                TestReportStatus? statusEnum = status.HasValue ? (TestReportStatus)status.Value : null;

                var reports = await _reportRepository.GetAllAsync(statusEnum, labLocationId, isRevision: false);

                // Collect unique BioIds for CreatedBy, CheckedBy, ApprovedBy, and RejectedBy to batch resolve role names
                var userBioIds = reports.Select(r => r.CreatedBy)
                    .Concat(reports.Where(r => r.CheckedBy.HasValue).Select(r => r.CheckedBy!.Value))
                    .Concat(reports.Where(r => r.ApprovedBy.HasValue).Select(r => r.ApprovedBy!.Value))
                    .Concat(reports.Where(r => r.RejectedBy.HasValue).Select(r => r.RejectedBy!.Value))
                    .Where(id => id > 0)
                    .Distinct()
                    .ToList();

                // Build bioId → "Username - RoleName" map in parallel HTTP + single SQL join query
                var bioIdToNameMap = await GetUserDisplayNamesAndRolesAsync(userBioIds);

                var list = reports.Select(r => {
                    var baseNo = r.TestRequest?.TestReportNo ?? string.Empty;
                    var displayNo = r.IsRevision ? $"{baseNo}{r.RevisionSuffix ?? "A"}" : baseNo;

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
                        r.IsRevision,
                        r.OriginalReportId,
                        r.OriginalReport?.TestRequest?.TestReportNo,
                        r.RevisionSuffix
                    );
                }).ToList();

                return Result.Ok(list);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ReportSummaryDto>>($"Error fetching reports: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  DELETE REPORT
        // ------------------------------------------------------------------ //
        public async Task<Result> DeleteReportAsync(int id, int userBioId)
        {
            return await _reportRepository.DeleteAsync(id, userBioId);
        }

        // ------------------------------------------------------------------ //
        //  SECONDARY COLUMNS MANAGEMENT
        // ------------------------------------------------------------------ //
        public async Task<Result<ReportColumnDto>> AddSecondaryColumnAsync(int reportId, int sectionId, AddSecondaryColumnDto dto, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail<ReportColumnDto>("Cannot modify an approved test report.");

                var section = await _context.TestReportSections
                    .Include(s => s.Columns)
                    .FirstOrDefaultAsync(s => s.Id == sectionId && s.TestReportId == reportId && !s.IsDelete);

                if (section == null)
                    return Result.Fail<ReportColumnDto>($"Test report section with ID {sectionId} was not found.");

                int nextSeq = section.Columns.Where(c => !c.IsDelete).Any()
                    ? section.Columns.Where(c => !c.IsDelete).Max(c => c.Sequence) + 1
                    : 1;

                var col = new ReportColumn
                {
                    TestReportSectionId = sectionId,
                    Name                = dto.Name,
                    DataType            = dto.DataType,
                    Sequence            = nextSeq,
                    FieldType           = FieldType.Secondary,
                    CreatedBy           = userBioId,
                    CreatedDate         = DateTime.UtcNow
                };

                _context.ReportColumns.Add(col);
                await _context.SaveChangesAsync();

                return Result.Ok(new ReportColumnDto(col.Id, col.Name, col.DataType.ToString(), col.FieldType.ToString(), col.Sequence));
            }
            catch (Exception ex)
            {
                return Result.Fail<ReportColumnDto>($"Error adding secondary column: {ex.Message}");
            }
        }

        public async Task<Result<ReportColumnDto>> UpdateReportColumnAsync(int reportId, int sectionId, int columnId, UpdateReportColumnDto dto, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail<ReportColumnDto>("Cannot modify an approved test report.");

                var col = await _context.ReportColumns
                    .FirstOrDefaultAsync(c => c.Id == columnId && c.TestReportSectionId == sectionId && !c.IsDelete);

                if (col == null)
                    return Result.Fail<ReportColumnDto>($"Report column with ID {columnId} was not found.");

                col.Name       = dto.Name;
                col.DataType   = dto.DataType;
                col.Sequence   = dto.Sequence;
                col.UpdatedBy  = userBioId;
                col.UpdateDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Result.Ok(new ReportColumnDto(col.Id, col.Name, col.DataType.ToString(), col.FieldType.ToString(), col.Sequence));
            }
            catch (Exception ex)
            {
                return Result.Fail<ReportColumnDto>($"Error updating report column: {ex.Message}");
            }
        }

        public async Task<Result> DeleteReportColumnAsync(int reportId, int sectionId, int columnId, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail("Cannot modify an approved test report.");

                var col = await _context.ReportColumns
                    .FirstOrDefaultAsync(c => c.Id == columnId && c.TestReportSectionId == sectionId && !c.IsDelete);

                if (col == null)
                    return Result.Fail($"Report column with ID {columnId} was not found.");

                col.IsDelete   = true;
                col.UpdatedBy  = userBioId;
                col.UpdateDate = DateTime.UtcNow;

                // Also soft delete associated cells
                var cells = await _context.ReportCells
                    .Where(c => c.ReportColumnId == columnId && !c.IsDelete)
                    .ToListAsync();

                foreach (var cell in cells)
                {
                    cell.IsDelete   = true;
                    cell.UpdatedBy  = userBioId;
                    cell.UpdateDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Error deleting report column: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SECONDARY ROWS MANAGEMENT
        // ------------------------------------------------------------------ //
        public async Task<Result<ReportRowDto>> AddSecondaryRowAsync(int reportId, int sectionId, AddSecondaryRowDto dto, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail<ReportRowDto>("Cannot modify an approved test report.");

                var section = await _context.TestReportSections
                    .Include(s => s.Rows)
                    .FirstOrDefaultAsync(s => s.Id == sectionId && s.TestReportId == reportId && !s.IsDelete);

                if (section == null)
                    return Result.Fail<ReportRowDto>($"Test report section with ID {sectionId} was not found.");

                int nextSeq = section.Rows.Where(r => !r.IsDelete).Any()
                    ? section.Rows.Where(r => !r.IsDelete).Max(r => r.Sequence) + 1
                    : 1;

                var row = new ReportRow
                {
                    TestReportSectionId = sectionId,
                    Name                = dto.Name,
                    Sequence            = nextSeq,
                    FieldType           = FieldType.Secondary,
                    CreatedBy           = userBioId,
                    CreatedDate         = DateTime.UtcNow
                };

                _context.ReportRows.Add(row);
                await _context.SaveChangesAsync();

                return Result.Ok(new ReportRowDto(row.Id, row.Name, row.FieldType.ToString(), row.Sequence));
            }
            catch (Exception ex)
            {
                return Result.Fail<ReportRowDto>($"Error adding secondary row: {ex.Message}");
            }
        }

        public async Task<Result<ReportRowDto>> UpdateReportRowAsync(int reportId, int sectionId, int rowId, UpdateReportRowDto dto, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail<ReportRowDto>("Cannot modify an approved test report.");
                var row = await _context.ReportRows
                    .FirstOrDefaultAsync(r => r.Id == rowId && r.TestReportSectionId == sectionId && !r.IsDelete);

                if (row == null)
                    return Result.Fail<ReportRowDto>($"Report row with ID {rowId} was not found.");

                row.Name       = dto.Name;
                row.Sequence   = dto.Sequence;
                row.UpdatedBy  = userBioId;
                row.UpdateDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Result.Ok(new ReportRowDto(row.Id, row.Name, row.FieldType.ToString(), row.Sequence));
            }
            catch (Exception ex)
            {
                return Result.Fail<ReportRowDto>($"Error updating report row: {ex.Message}");
            }
        }

        public async Task<Result> DeleteReportRowAsync(int reportId, int sectionId, int rowId, int userBioId)
        {
            try
            {
                var report = await _context.TestReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reportId && !r.IsDelete);
                if (report != null && report.Status == TestReportStatus.Approved)
                    return Result.Fail("Cannot modify an approved test report.");

                var row = await _context.ReportRows
                    .FirstOrDefaultAsync(r => r.Id == rowId && r.TestReportSectionId == sectionId && !r.IsDelete);

                if (row == null)
                    return Result.Fail($"Report row with ID {rowId} was not found.");

                row.IsDelete   = true;
                row.UpdatedBy  = userBioId;
                row.UpdateDate = DateTime.UtcNow;

                // Also soft delete associated cells
                var cells = await _context.ReportCells
                    .Where(c => c.ReportRowId == rowId && !c.IsDelete)
                    .ToListAsync();

                foreach (var cell in cells)
                {
                    cell.IsDelete   = true;
                    cell.UpdatedBy  = userBioId;
                    cell.UpdateDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Error deleting report row: {ex.Message}");
            }
        }
        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER: Batch Resolve "Username - RoleName" from BioIds
        //  Fetches external names in parallel HTTP tasks (with IMemoryCache)
        //  Fetches local DB roles in a single LINQ outer-join query
        // ------------------------------------------------------------------ //
        private async Task<Dictionary<int, string>> GetUserDisplayNamesAndRolesAsync(IEnumerable<int> bioIds, bool includeExternalNames = true)
        {
            var result = new Dictionary<int, string>();
            var idList = bioIds?.Where(b => b > 0).Distinct().ToList();
            if (idList == null || idList.Count == 0) return result;

            try
            {
                // 1. Fetch external names concurrently in parallel (safely guarded per BioId)
                var nameMap = new Dictionary<int, string?>();
                if (includeExternalNames)
                {
                    var nameTasks = idList.Select(async bioId =>
                    {
                        var r = await SafeExecuteExternalCallAsync(() => _internalApiService.GetNameByBioIdAsync(bioId), $"UserBio:{bioId}");
                        return (BioId: bioId, Name: r.IsSuccess && !string.IsNullOrWhiteSpace(r.Value?.EmpName) ? r.Value.EmpName : null);
                    });
                    var names = await Task.WhenAll(nameTasks);
                    nameMap = names.ToDictionary(x => x.BioId, x => x.Name);
                }

                // 2. Fetch all roles in a single database LINQ join query
                var roleMap = await (
                    from u in _context.Users.AsNoTracking()
                    where idList.Contains(u.UserBioId) && !u.IsDelete
                    join rm in _context.RoleMappings.AsNoTracking().Where(x => !x.IsDelete) on u.UsersId equals rm.UserId into rmGroup
                    from rm in rmGroup.DefaultIfEmpty()
                    join r in _context.Roles.AsNoTracking().Where(x => !x.IsDelete) on rm.RoleId equals r.RoleId into rGroup
                    from r in rGroup.DefaultIfEmpty()
                    select new { u.UserBioId, RoleName = r != null ? r.RoleName : null }
                ).ToDictionaryAsync(x => x.UserBioId, x => x.RoleName);

                foreach (var bioId in idList)
                {
                    nameMap.TryGetValue(bioId, out var empName);
                    roleMap.TryGetValue(bioId, out var roleName);

                    if (!string.IsNullOrWhiteSpace(empName) && !string.IsNullOrWhiteSpace(roleName))
                    {
                        result[bioId] = $"{empName} - {roleName}";
                    }
                    else if (!string.IsNullOrWhiteSpace(empName))
                    {
                        result[bioId] = empName;
                    }
                    else if (!string.IsNullOrWhiteSpace(roleName))
                    {
                        result[bioId] = roleName;
                    }
                    else
                    {
                        result[bioId] = bioId.ToString();
                    }
                }
            }
            catch
            {
                foreach (var bioId in idList)
                {
                    if (!result.ContainsKey(bioId))
                        result[bioId] = bioId.ToString();
                }
            }

            return result;
        }

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER: Resolve "Username - RoleName" from BioId
        //  Username  : fetched from external API (GetNameByBioIdAsync)
        //  RoleName  : fetched from local DB — BioId → Users.UsersId → RoleMappings → Role.RoleName
        // ------------------------------------------------------------------ //
        private async Task<string?> GetUserNameAndRoleAsync(int bioId)
        {
            if (bioId <= 0) return null;

            try
            {
                // Step 1: Get employee name from external API
                string? empName = null;
                var userResult = await _internalApiService.GetNameByBioIdAsync(bioId);
                if (userResult.IsSuccess && !string.IsNullOrWhiteSpace(userResult.Value?.EmpName))
                    empName = userResult.Value.EmpName;

                // Step 2: BioId → UsersId (local DB)
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserBioId == bioId && !u.IsDelete);

                string? roleName = null;
                if (user != null)
                {
                    // Step 3: UsersId → RoleMapping → Role.RoleName
                    var roleMapping = await _context.RoleMappings
                        .Include(rm => rm.role)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(rm => rm.UserId == user.UsersId && !rm.IsDelete);

                    roleName = roleMapping?.role?.RoleName;
                }

                // Combine: "EmpName - RoleName", falling back gracefully
                if (!string.IsNullOrWhiteSpace(empName) && !string.IsNullOrWhiteSpace(roleName))
                    return $"{empName} - {roleName}";

                if (!string.IsNullOrWhiteSpace(empName))
                    return empName;

                if (!string.IsNullOrWhiteSpace(roleName))
                    return roleName;

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}
