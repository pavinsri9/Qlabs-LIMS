using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class CustomerReviewService : ICustomerReviewService
    {
        private readonly ICustomerReviewRepository _repository;

        public CustomerReviewService(ICustomerReviewRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<CustomerReviewResponseDto>> CreateAsync(CreateCustomerReviewDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Review))
                    return Result.Fail<CustomerReviewResponseDto>("Review text cannot be empty.");

                var entity = new CustomerReview
                {
                    Review      = dto.Review.Trim(),
                    IsActive    = dto.IsActive,
                    CreatedBy   = userBioId,
                    CreatedDate = DateTime.UtcNow,
                    IsDelete    = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<CustomerReviewResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.CustomerReviewId);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<CustomerReviewResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<CustomerReviewResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<CustomerReviewResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<CustomerReviewResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<Result<IEnumerable<CustomerReviewResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<CustomerReviewResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<CustomerReviewResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<CustomerReviewResponseDto>("Customer review not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<CustomerReviewResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<CustomerReviewResponseDto>> UpdateAsync(int id, UpdateCustomerReviewDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Review))
                    return Result.Fail<CustomerReviewResponseDto>("Review text cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<CustomerReviewResponseDto>("Customer review not found.");

                entity.Review     = dto.Review.Trim();
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<CustomerReviewResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<CustomerReviewResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<CustomerReviewResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<CustomerReviewResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<CustomerReviewResponseDto>("Customer review not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<CustomerReviewResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<CustomerReviewResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<CustomerReviewResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Customer review not found.");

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