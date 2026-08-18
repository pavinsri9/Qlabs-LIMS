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
        //  GET REPORT BY BARCODE (With Live ERP & Mapped Templates)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> GetReportByBarcodeAsync(string barCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(barCode))
                    return Result.Fail<TestReportDetailResponseDto>("Barcode is required.");

                // 1. Fetch TestRequest with relationships
                var testRequest = await _context.TestRequests
                    .Include(tr => tr.SampleType)
                    .Include(tr => tr.WashCares)
                    .Include(tr => tr.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Columns)
                    .Include(tr => tr.Tests)
                        .ThenInclude(t => t.ReportTemplate)
                            .ThenInclude(tpl => tpl!.Rows)
                    .FirstOrDefaultAsync(tr => tr.BarCode == barCode && !tr.IsDelete);

                if (testRequest == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test request with barcode '{barCode}' was not found.");

                // 2. Fetch Live ERP Fabric & Combo Details
                List<FabricDetailsDto>? fabricList = null;
                OrderComboResponseDto? orderCombo = null;

                try
                {
                    var fabricResult = await _internalApiService.GetFabricDetailsAsync(testRequest.JobId.ToString());
                    if (fabricResult.IsSuccess)
                        fabricList = fabricResult.Value;

                    var comboResult = await _internalApiService.GetOrderComboAsync(
                        testRequest.JobId.ToString(),
                        testRequest.JobNoId,
                        testRequest.FabricId.ToString());
                    if (comboResult.IsSuccess)
                        orderCombo = comboResult.Value;
                }
                catch
                {
                    // Fallback gracefully if internal API is temporarily unavailable
                }

                // 3. Match specific fabric details
                var matchedFabric = fabricList?.FirstOrDefault(f => f.FabricId == testRequest.FabricId)
                                    ?? fabricList?.FirstOrDefault();
                var jobHeader = orderCombo?.JobDetails?.FirstOrDefault();

                // 4. Check for existing TestReport in Database
                var existingReport = await _reportRepository.GetByBarcodeWithDetailsAsync(barCode);

                // 5. Construct Test Sections (from existing report or initialize from Test Templates)
                var sectionDtos = new List<ReportSectionDetailDto>();

                if (existingReport != null && existingReport.Sections.Any())
                {
                    // Map saved sections
                    foreach (var section in existingReport.Sections.OrderBy(s => s.DisplayOrder))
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
                            section.Description ?? section.Template?.Description,
                            colDtos,
                            rowDtos,
                            cellDtos
                        ));
                    }
                }
                else
                {
                    // Pre-populate sections dynamically from TestRequest.Tests & mapped templates
                    int displayOrder = 1;
                    foreach (var test in testRequest.Tests.Where(t => !t.IsDelete))
                    {
                        var template = test.ReportTemplate;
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
                            cellDtos
                        ));
                        displayOrder++;
                    }
                }

                // 6. Build Sample Details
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
                    testRequest.PrintType,
                    testRequest.WashCares.Select(w => new ReportWashCareDto(
                        w.GroupId,
                        w.WashCareInstructionId,
                        w.WashCareInstructionName
                    )).ToList()
                );

                // 7. Build Test Summary
                var receivedDate = testRequest.ReceivedDate;
                var approvedDate = existingReport?.ApprovedDate;
                string testPeriod = approvedDate.HasValue
                    ? $"{receivedDate:dd/MM/yyyy} to {approvedDate.Value:dd/MM/yyyy}"
                    : $"In Progress (Received: {receivedDate:dd/MM/yyyy})";

                var testSummaryDto = new ReportTestSummaryDto(
                    receivedDate,
                    approvedDate,
                    testPeriod,
                    testRequest.SampleType?.SampleName
                );

                // 8. Assemble Full Response
                var status = existingReport?.Status ?? TestReportStatus.Draft;
                var labLocation = existingReport?.LabLocation ?? LabLocation.PanickampalayamPerundurai;

                var response = new TestReportDetailResponseDto(
                    existingReport?.Id,
                    testRequest.TestRequestId,
                    testRequest.BarCode,
                    (int)status,
                    status.ToString(),
                    new LabLocationDto((int)labLocation, "Panickampalayam, Perundurai"),
                    new ReportCustomerDetailsDto(testRequest.ApplicantName, testRequest.ContactPersonName),
                    sampleDetailsDto,
                    testSummaryDto,
                    existingReport?.CreatedBy ?? testRequest.UserBioId,
                    existingReport?.ApprovedBy,
                    existingReport?.ApprovedDate,
                    sectionDtos
                );

                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error loading report by barcode: {ex.Message}");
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
                    .FirstOrDefaultAsync(tr => tr.BarCode == dto.BarCode && !tr.IsDelete);

                if (testRequest == null)
                    return Result.Fail<TestReportDetailResponseDto>($"Test request with barcode '{dto.BarCode}' was not found.");

                var existingReport = await _reportRepository.GetByBarcodeWithDetailsAsync(dto.BarCode);
                TestReport report;

                if (existingReport == null)
                {
                    report = new TestReport
                    {
                        TestRequestId = testRequest.TestRequestId,
                        BarCode       = dto.BarCode,
                        LabLocation   = dto.LabLocation,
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
                    report.LabLocation = dto.LabLocation;
                    report.Status      = dto.Status;
                    report.Remarks     = dto.Remarks;
                    report.UpdatedBy   = userBioId;
                    report.UpdateDate  = DateTime.UtcNow;
                }

                // Process Sections and Cells
                if (dto.Sections != null && dto.Sections.Any())
                {
                    int order = 1;
                    foreach (var sectionDto in dto.Sections)
                    {
                        var section = report.Sections.FirstOrDefault(s => s.TestId == sectionDto.TestId);
                        var testEntity = testRequest.Tests.FirstOrDefault(t => t.Id == sectionDto.TestId);
                        var template = testEntity?.ReportTemplate;

                        if (section == null)
                        {
                            section = new TestReportSection
                            {
                                TestReportId         = report.Id,
                                TestId               = sectionDto.TestId,
                                TemplateId           = sectionDto.TemplateId ?? template?.Id,
                                TemplateVersionUsed  = template?.Version ?? 1,
                                TestName             = testEntity?.TestName ?? "Test",
                                Description          = template?.Description,
                                DisplayOrder         = order++,
                                CreatedBy            = userBioId,
                                CreatedDate          = DateTime.UtcNow,
                                UpdateDate           = DateTime.UtcNow
                            };

                            // Clone columns from template if template exists
                            if (template != null)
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

                        // Upsert Cells for this Section
                        if (sectionDto.Cells != null && sectionDto.Cells.Any())
                        {
                            foreach (var cellItem in sectionDto.Cells)
                            {
                                var existingCell = section.Cells.FirstOrDefault(c =>
                                    c.ReportRowId == cellItem.RowId && c.ReportColumnId == cellItem.ColumnId);

                                if (existingCell != null)
                                {
                                    existingCell.Value      = cellItem.Value;
                                    existingCell.UpdatedBy  = userBioId;
                                    existingCell.UpdateDate = DateTime.UtcNow;
                                }
                                else
                                {
                                    section.Cells.Add(new ReportCell
                                    {
                                        TestReportSectionId = section.Id,
                                        ReportRowId         = cellItem.RowId,
                                        ReportColumnId      = cellItem.ColumnId,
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
                return await GetReportByBarcodeAsync(dto.BarCode);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error saving report: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET REPORT BY ID
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> GetReportByIdAsync(int id)
        {
            var report = await _reportRepository.GetByIdAsync(id);
            if (report == null)
                return Result.Fail<TestReportDetailResponseDto>($"Test report with ID {id} was not found.");

            return await GetReportByBarcodeAsync(report.BarCode);
        }

        // ------------------------------------------------------------------ //
        //  UPDATE REPORT STATUS (Approve / Reject Workflow)
        // ------------------------------------------------------------------ //
        public async Task<Result<TestReportDetailResponseDto>> UpdateReportStatusAsync(int id, UpdateTestReportStatusDto dto, int userBioId)
        {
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

                if (dto.Status == TestReportStatus.Approved)
                {
                    report.ApprovedBy   = userBioId;
                    report.ApprovedDate = DateTime.UtcNow;
                }
                else if (dto.Status == TestReportStatus.Reject)
                {
                    report.ApprovedBy   = userBioId;
                    report.ApprovedDate = DateTime.UtcNow;
                }

                await _reportRepository.UpdateAsync(report);
                return await GetReportByBarcodeAsync(report.BarCode);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestReportDetailResponseDto>($"Error updating report status: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL REPORTS LIST
        // ------------------------------------------------------------------ //
        public async Task<Result<List<ReportSummaryDto>>> GetReportsAsync(int? status = null, int? labLocation = null)
        {
            try
            {
                TestReportStatus? statusEnum = status.HasValue ? (TestReportStatus)status.Value : null;
                LabLocation? locationEnum    = labLocation.HasValue ? (LabLocation)labLocation.Value : null;

                var reports = await _reportRepository.GetAllAsync(statusEnum, locationEnum);

                var list = reports.Select(r => new ReportSummaryDto(
                    r.Id,
                    r.TestRequestId,
                    r.BarCode,
                    (int)r.Status,
                    r.Status.ToString(),
                    (int)r.LabLocation,
                    "Panickampalayam, Perundurai",
                    r.TestRequest?.ApplicantName,
                    r.TestRequest?.JobNo,
                    r.CreatedBy,
                    r.ApprovedBy,
                    r.ApprovedDate,
                    r.CreatedDate,
                    r.UpdateDate
                )).ToList();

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
    }
}
