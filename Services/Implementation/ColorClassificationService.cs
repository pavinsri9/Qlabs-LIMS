using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ColorClassificationDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class ColorClassificationService : IColorClassificationService
    {
        private readonly IColorClassificationRepository _repository;

        public ColorClassificationService(IColorClassificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<ColorClassificationResponseDto>> CreateAsync(CreateColorClassificationDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.ClassificationName))
                    return Result.Fail<ColorClassificationResponseDto>("Color classification name cannot be empty.");

                var trimmedName = dto.ClassificationName.Trim();
                if (await _repository.ExistsByNameAsync(trimmedName))
                    return Result.Fail<ColorClassificationResponseDto>("This color classification already exists.");

                var entity = new ColorClassification
                {
                    ClassificationName = trimmedName,
                    IsActive = dto.IsActive,
                    CreatedBy = userBioId,
                    CreatedDate = DateTime.UtcNow,
                    IsDelete = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<ColorClassificationResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.Id);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<ColorClassificationResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorClassificationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<ColorClassificationResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ColorClassificationResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<ColorClassificationResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<ColorClassificationResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorClassificationResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);
                if (record == null)
                    return Result.Fail<ColorClassificationResponseDto>("Color classification not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorClassificationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorClassificationResponseDto>> UpdateAsync(int id, UpdateColorClassificationDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.ClassificationName))
                    return Result.Fail<ColorClassificationResponseDto>("Color classification name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<ColorClassificationResponseDto>("Color classification not found.");

                var trimmedName = dto.ClassificationName.Trim();
                if (await _repository.ExistsByNameAsync(trimmedName, excludeId: id))
                    return Result.Fail<ColorClassificationResponseDto>("This color classification already exists.");

                entity.ClassificationName = trimmedName;
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<ColorClassificationResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<ColorClassificationResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorClassificationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorClassificationResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<ColorClassificationResponseDto>("Color classification not found.");

                entity.IsActive = isActive ?? !entity.IsActive;
                entity.UpdatedBy = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<ColorClassificationResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<ColorClassificationResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorClassificationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail("Color classification not found.");

                if (await _repository.IsReferencedInTestRequestsAsync(id))
                    return Result.Fail("Cannot delete color classification because it is used in one or more test requests.");

                entity.UpdatedBy = userBioId;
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
