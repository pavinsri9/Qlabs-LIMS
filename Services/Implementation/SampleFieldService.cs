using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.SampleFieldDto;
using Qlabs.Models.Entity;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class SampleFieldService : ISampleFieldService
    {
        private readonly ISampleFieldRepository _repository;

        public SampleFieldService(ISampleFieldRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<SampleFieldResponseDto>>> GetAllAsync(bool includeInactive = false)
        {
            var entities = await _repository.GetAllAsync(includeInactive);
            var dtos = entities.Select(MapToResponseDto);
            return Result.Ok(dtos);
        }

        public async Task<Result<SampleFieldResponseDto>> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdWithCategoriesAsync(id);
            if (entity == null)
            {
                return Result.Fail<SampleFieldResponseDto>($"Sample field with ID {id} was not found.");
            }
            return Result.Ok(MapToResponseDto(entity));
        }

        public async Task<Result<IEnumerable<SampleFieldResponseDto>>> GetFieldsByCategoryIdAsync(int categoryId)
        {
            var entities = await _repository.GetFieldsByCategoryIdAsync(categoryId);
            var dtos = entities.Select(MapToResponseDto);
            return Result.Ok(dtos);
        }

        public async Task<Result<SampleFieldResponseDto>> CreateAsync(CreateSampleFieldDto dto, int userBioId)
        {
            if (string.IsNullOrWhiteSpace(dto.FieldName))
            {
                return Result.Fail<SampleFieldResponseDto>("Field Name is required.");
            }

            if (dto.Type == SampleFieldType.ApiField && string.IsNullOrWhiteSpace(dto.ApiFieldKey))
            {
                return Result.Fail<SampleFieldResponseDto>("API Field Key is required when Field Type is API Field.");
            }

            if (await _repository.ExistsByNameAsync(dto.FieldName))
            {
                return Result.Fail<SampleFieldResponseDto>($"Sample field with name '{dto.FieldName}' already exists.");
            }

            var entity = new SampleFieldMaster
            {
                FieldName = dto.FieldName.Trim(),
                Type = dto.Type,
                ApiFieldKey = dto.Type == SampleFieldType.ApiField ? dto.ApiFieldKey?.Trim() : null,
                IsActive = dto.IsActive,
                IsEditable = dto.Type == SampleFieldType.CustomField ? true : dto.IsEditable
            };

            var createResult = await _repository.CreateAsync(entity, dto.CategoryIds, userBioId);
            if (createResult.IsFailed)
            {
                return Result.Fail<SampleFieldResponseDto>(createResult.Errors);
            }

            var reloaded = await _repository.GetByIdWithCategoriesAsync(entity.Id);
            return Result.Ok(MapToResponseDto(reloaded ?? entity));
        }

        public async Task<Result> UpdateAsync(int id, UpdateSampleFieldDto dto, int userBioId)
        {
            if (string.IsNullOrWhiteSpace(dto.FieldName))
            {
                return Result.Fail("Field Name is required.");
            }

            if (dto.Type == SampleFieldType.ApiField && string.IsNullOrWhiteSpace(dto.ApiFieldKey))
            {
                return Result.Fail("API Field Key is required when Field Type is API Field.");
            }

            if (await _repository.ExistsByNameAsync(dto.FieldName, id))
            {
                return Result.Fail($"Sample field with name '{dto.FieldName}' already exists.");
            }

            var entity = new SampleFieldMaster
            {
                Id = id,
                FieldName = dto.FieldName.Trim(),
                Type = dto.Type,
                ApiFieldKey = dto.Type == SampleFieldType.ApiField ? dto.ApiFieldKey?.Trim() : null,
                IsActive = dto.IsActive,
                IsEditable = dto.Type == SampleFieldType.CustomField ? true : dto.IsEditable
            };

            return await _repository.UpdateAsync(entity, dto.CategoryIds, userBioId);
        }

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            return await _repository.SoftDeleteAsync(id, userBioId);
        }

        public async Task<Result> ToggleStatusAsync(int id, bool? isActive, int userBioId)
        {
            return await _repository.ToggleStatusAsync(id, isActive, userBioId);
        }

        private static SampleFieldResponseDto MapToResponseDto(SampleFieldMaster sf)
        {
            return new SampleFieldResponseDto(
                sf.Id,
                sf.FieldName,
                sf.Type,
                sf.ApiFieldKey,
                sf.IsActive,
                sf.IsEditable,
                sf.CategoryMappings
                    .Where(cm => !cm.IsDelete && cm.Category != null)
                    .Select(cm => new CategorySummaryDto(cm.CategoryId, cm.Category!.Name))
                    .ToList()
            );
        }
    }
}

