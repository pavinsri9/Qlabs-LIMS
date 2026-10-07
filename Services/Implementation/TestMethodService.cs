using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.TestMethodDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class TestMethodService : ITestMethodService
    {
        private readonly ITestMethodRepository _repository;
        private readonly AppDbContext _context;

        public TestMethodService(ITestMethodRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<Result<TestMethodResponseDto>> CreateAsync(CreateTestMethodDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.TestMethodName))
                    return Result.Fail<TestMethodResponseDto>("TestMethodName cannot be empty.");

                var standardExists = await _context.TestStandards
                    .AnyAsync(s => s.TestStandardId == dto.TestStandardId && !s.IsDelete);

                if (!standardExists)
                    return Result.Fail<TestMethodResponseDto>($"TestStandard with ID {dto.TestStandardId} does not exist.");

                var entity = new TestMethod
                {
                    TestStandardId = dto.TestStandardId,
                    TestMethodName = dto.TestMethodName.Trim(),
                    Description    = dto.Description?.Trim(),
                    CreatedBy      = userBioId,
                    CreatedDate    = DateTime.UtcNow,
                    IsDelete       = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<TestMethodResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.TestMethodId);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestMethodResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestMethodResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<TestMethodResponseDto>>> GetAllAsync(int? testStandardId = null)
        {
            try
            {
                var records = await _repository.GetAllAsync(testStandardId);
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestMethodResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<TestMethodResponseDto>>> GetDropdownAsync(int? testStandardId = null)
        {
            try
            {
                var records = await _repository.GetDropdownAsync(testStandardId);
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<TestMethodResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<TestMethodResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);
                return record != null
                    ? Result.Ok(record)
                    : Result.Fail<TestMethodResponseDto>("Test method not found.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestMethodResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<TestMethodResponseDto>> UpdateAsync(int id, UpdateTestMethodDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.TestMethodName))
                    return Result.Fail<TestMethodResponseDto>("TestMethodName cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestMethodResponseDto>("Test method not found.");

                var standardExists = await _context.TestStandards
                    .AnyAsync(s => s.TestStandardId == dto.TestStandardId && !s.IsDelete);

                if (!standardExists)
                    return Result.Fail<TestMethodResponseDto>($"TestStandard with ID {dto.TestStandardId} does not exist.");

                entity.TestStandardId = dto.TestStandardId;
                entity.TestMethodName = dto.TestMethodName.Trim();
                entity.Description    = dto.Description?.Trim();
                entity.UpdatedBy      = userBioId;
                entity.UpdateDate     = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestMethodResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestMethodResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestMethodResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<TestMethodResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<TestMethodResponseDto>("Test method not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<TestMethodResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<TestMethodResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<TestMethodResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail("Test method not found.");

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
