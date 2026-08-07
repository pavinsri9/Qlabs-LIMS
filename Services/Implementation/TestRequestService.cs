using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.DTOs.TestRequestDto;
using Qlabs.Models.DTOs.WashCareInstructionDto;
using Qlabs.Models.Entity;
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

                if (string.IsNullOrWhiteSpace(dto.SelectedColor))
                    return Result.Fail<TestRequestResponseDto>("Selected color is required.");

                // Validate SampleType existence
                var sampleTypeExists = await _context.SampleTypes.AnyAsync(st => st.SampleId == dto.SampleTypeId && !st.IsDelete);
                if (!sampleTypeExists)
                    return Result.Fail<TestRequestResponseDto>($"SampleType with ID {dto.SampleTypeId} does not exist.");

                // Call Internal API to fetch job details and validate selected color
                var jobResult = await _internalApiService.GetJobNumberAsync(dto.JobNo);
                if (jobResult.IsFailed)
                {
                    return Result.Fail<TestRequestResponseDto>(
                        $"Internal API error: {string.Join(", ", jobResult.Errors.Select(e => e.Message))}");
                }

                var jobDetails = jobResult.Value;
                var availableColors = jobDetails.Color ?? new List<string>();

                // Validate that SelectedColor exists inside Internal API Color list
                if (availableColors.Count > 0 &&
                    !availableColors.Any(c => string.Equals(c?.Trim(), dto.SelectedColor?.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return Result.Fail<TestRequestResponseDto>(
                        $"Selected color '{dto.SelectedColor}' is invalid for Job '{dto.JobNo}'. Available colors: [{string.Join(", ", availableColors)}]");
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

                var entity = new TestRequest
                {
                    SampleTypeId       = dto.SampleTypeId,
                    JobNo              = dto.JobNo.Trim(),
                    SelectedColor      = dto.SelectedColor.Trim(),
                    Brand              = dto.Brand,
                    EndUse             = dto.EndUse,
                    Counts             = dto.Counts,
                    Dia                = dto.Dia,
                    Size               = dto.Size,
                    BuyingOffice       = dto.BuyingOffice,
                    Lot                = dto.Lot,
                    Destination        = dto.Destination,
                    ProdTime           = dto.ProdTime,
                    Others             = dto.Others,
                    FrabicContent      = dto.FrabicContent,
                    ServiceTime        = dto.ServiceTime,
                    RequireDate        = dto.RequireDate,
                    RequireTime        = dto.RequireTime,
                    ReceivedUserBioId = dto.ReceivedUserBioId,
                    ReceivedDate       = DateTime.UtcNow,
                    CreatedBy          = userBioId,
                    CreatedDate        = DateTime.UtcNow,
                    IsDelete           = false,
                    WashCares          = washCares,
                    Tests              = tests,
                    CustomerReviews    = customerReviews
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(createResult.Errors);

                // Fetch created entity to ensure fresh relationships
                var createdEntity = await _repository.GetByIdAsync(createResult.Value.TestRequestId);
                return Result.Ok(MapToResponseDto(createdEntity ?? createResult.Value, jobDetails));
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
                    var jobResult = await _internalApiService.GetJobNumberAsync(entity.JobNo);
                    var jobDetails = jobResult.IsSuccess ? jobResult.Value : null;

                    resultList.Add(MapToResponseDto(entity, jobDetails));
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

                var jobResult = await _internalApiService.GetJobNumberAsync(entity.JobNo);
                var jobDetails = jobResult.IsSuccess ? jobResult.Value : null;

                return Result.Ok(MapToResponseDto(entity, jobDetails));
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

                if (string.IsNullOrWhiteSpace(dto.SelectedColor))
                    return Result.Fail<TestRequestResponseDto>("Selected color is required.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestRequestResponseDto>("Test request not found.");

                // Validate SampleType existence
                var sampleTypeExists = await _context.SampleTypes.AnyAsync(st => st.SampleId == dto.SampleTypeId && !st.IsDelete);
                if (!sampleTypeExists)
                    return Result.Fail<TestRequestResponseDto>($"SampleType with ID {dto.SampleTypeId} does not exist.");

                // Call Internal API to validate selected color
                var jobResult = await _internalApiService.GetJobNumberAsync(dto.JobNo);
                if (jobResult.IsFailed)
                {
                    return Result.Fail<TestRequestResponseDto>(
                        $"Internal API error: {string.Join(", ", jobResult.Errors.Select(e => e.Message))}");
                }

                var jobDetails = jobResult.Value;
                var availableColors = jobDetails.Color ?? new List<string>();

                if (availableColors.Count > 0 &&
                    !availableColors.Any(c => string.Equals(c?.Trim(), dto.SelectedColor?.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return Result.Fail<TestRequestResponseDto>(
                        $"Selected color '{dto.SelectedColor}' is invalid for Job '{dto.JobNo}'. Available colors: [{string.Join(", ", availableColors)}]");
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

                entity.SampleTypeId       = dto.SampleTypeId;
                entity.JobNo              = dto.JobNo.Trim();
                entity.SelectedColor      = dto.SelectedColor.Trim();
                entity.Brand              = dto.Brand;
                entity.EndUse             = dto.EndUse;
                entity.Counts             = dto.Counts;
                entity.Dia                = dto.Dia;
                entity.Size               = dto.Size;
                entity.BuyingOffice       = dto.BuyingOffice;
                entity.Lot                = dto.Lot;
                entity.Destination        = dto.Destination;
                entity.ProdTime           = dto.ProdTime;
                entity.Others             = dto.Others;
                entity.FrabicContent      = dto.FrabicContent;
                entity.ServiceTime        = dto.ServiceTime;
                entity.RequireDate        = dto.RequireDate;
                entity.RequireTime        = dto.RequireTime;
                entity.ReceivedUserBioId = dto.ReceivedUserBioId;
                entity.UpdatedBy          = userBioId;
                entity.UpdateDate         = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestRequestResponseDto>(updateResult.Errors);

                return Result.Ok(MapToResponseDto(entity, jobDetails));
            }
            catch (Exception ex)
            {
                return Result.Fail<TestRequestResponseDto>($"Unexpected error while updating test request: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  SOFT DELETE (Uses repository.UpdateAsync instead of repository delete method)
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

        private static TestRequestResponseDto MapToResponseDto(TestRequest entity, Models.DTOs.JobNumberDto? jobDetails)
        {
            return new TestRequestResponseDto
            {
                TestRequestId     = entity.TestRequestId,
                SampleTypeId       = entity.SampleTypeId,
                SampleTypeName     = entity.SampleType?.SampleName ?? string.Empty,
                JobNo              = entity.JobNo,
                SelectedColor      = entity.SelectedColor,
                Brand              = entity.Brand,
                EndUse             = entity.EndUse,
                Counts             = entity.Counts,
                Dia                = entity.Dia,
                Size               = entity.Size,
                BuyingOffice       = entity.BuyingOffice,
                Lot                = entity.Lot,
                Destination        = entity.Destination,
                ProdTime           = entity.ProdTime,
                Others             = entity.Others,
                FrabicContent      = entity.FrabicContent,
                ServiceTime        = entity.ServiceTime,
                RequireDate        = entity.RequireDate,
                RequireTime        = entity.RequireTime,
                ReceivedUserBioId = entity.ReceivedUserBioId,
                ReceivedDate       = entity.ReceivedDate,

                // Merged Internal API fields
                StyleNoName     = jobDetails?.StyleNoName,
                Buyer           = jobDetails?.Buyer,
                AgeGroup        = jobDetails?.AgeGroup,
                FabricType      = jobDetails?.FabricType,
                RequiredGsm     = jobDetails?.RequiredGsm,
                AvailableColors = jobDetails?.Color ?? new List<string>(),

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
                    TestName = t.TestName
                }).ToList(),

                CustomerReviews = entity.CustomerReviews.Select(cr => new CustomerReviewResponseDto
                {
                    CustomerReviewId = cr.CustomerReviewId,
                    Review           = cr.Review,
                    Status           = cr.status
                }).ToList()
            };
        }
    }
}
