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
                    Status              = TestRequestStatus.Draft,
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
                var resultList = new List<TestRequestResponseDto>();

                foreach (var entity in entities)
                {
                    var fabricResult = await _internalApiService.GetFabricDetailsAsync(entity.JobId.ToString());
                    var fabricList = fabricResult.IsSuccess && fabricResult.Value != null
                        ? fabricResult.Value.Where(f => f.FabricId == entity.FabricId).ToList()
                        : null;

                    var comboResult = await _internalApiService.GetOrderComboAsync(entity.JobId.ToString(), entity.JobNoId, entity.FabricId.ToString());

                    resultList.Add(MapToResponseDto(
                        entity,
                        fabricList,
                        comboResult.IsSuccess ? comboResult.Value : null));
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

                var fabricResult = await _internalApiService.GetFabricDetailsAsync(entity.JobId.ToString());
                var fabricList = fabricResult.IsSuccess && fabricResult.Value != null
                    ? fabricResult.Value.Where(f => f.FabricId == entity.FabricId).ToList()
                    : null;

                var comboResult = await _internalApiService.GetOrderComboAsync(entity.JobId.ToString(), entity.JobNoId, entity.FabricId.ToString());

                return Result.Ok(MapToResponseDto(
                    entity,
                    fabricList,
                    comboResult.IsSuccess ? comboResult.Value : null));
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
                    comboResult.IsSuccess ? comboResult.Value : null));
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
            OrderComboResponseDto? comboDetails)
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
                }).ToList()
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
