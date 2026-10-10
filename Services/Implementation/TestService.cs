using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.TestDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class TestService : ITestService
    {
        private readonly ITestRepository _repository;

        public TestService(ITestRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestResponseDto>> CreateAsync(CreateTestDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.TestName))
                    return Result.Fail<TestResponseDto>("Test name cannot be empty.");

                dto.TestName = dto.TestName.Trim().ToUpper();

                // Validate ReportTemplateId if provided
                if (dto.ReportTemplateId.HasValue)
                {
                    var templateExists = await _repository.ReportTemplateExistsAsync(dto.ReportTemplateId.Value);
                    if (!templateExists)
                        return Result.Fail<TestResponseDto>($"ReportTemplate with ID {dto.ReportTemplateId.Value} not found or is inactive.");
                }

                var entity = new Test
                {
                    TestName         = dto.TestName,
                    Remarks          = dto.Remarks?.Trim(),
                    ReportTemplateId = dto.ReportTemplateId,
                    CategoryId       = dto.CategoryId,
                    IsActive         = dto.IsActive,
                    CreatedBy        = userBioId,
                    CreatedDate      = DateTime.UtcNow,
                    IsDelete         = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<TestResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.Id);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<TestResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<Result<IEnumerable<TestResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<TestResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<TestResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<TestResponseDto>("Test not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<TestResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<TestResponseDto>> UpdateAsync(int id, UpdateTestDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.TestName))
                    return Result.Fail<TestResponseDto>("Test name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestResponseDto>("Test not found.");

                // Validate ReportTemplateId if provided (null clears the mapping)
                if (dto.ReportTemplateId.HasValue)
                {
                    var templateExists = await _repository.ReportTemplateExistsAsync(dto.ReportTemplateId.Value);
                    if (!templateExists)
                        return Result.Fail<TestResponseDto>($"ReportTemplate with ID {dto.ReportTemplateId.Value} not found or is inactive.");
                }

                entity.TestName         = dto.TestName.Trim();
                entity.Remarks          = dto.Remarks?.Trim();
                entity.ReportTemplateId = dto.ReportTemplateId;
                entity.CategoryId       = dto.CategoryId;
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy        = userBioId;
                entity.UpdateDate       = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE STATUS (PATCH)
        // ------------------------------------------------------------------ //

        public async Task<Result<TestResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestResponseDto>("Test not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Test not found.");

                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var result = await _repository.SoftDeleteAsync(entity);
                return result.IsFailed ? Result.Fail(result.Errors) : Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error: {ex.Message}");
            }
        }
    }
}
