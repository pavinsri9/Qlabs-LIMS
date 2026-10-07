using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ColorFastnessDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class ColorFastnessService : IColorFastnessService
    {
        private readonly IColorFastnessRepository _repository;

        public ColorFastnessService(IColorFastnessRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<ColorFastnessResponseDto>> CreateAsync(CreateColorFastnessDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.ColorFastnessName))
                    return Result.Fail<ColorFastnessResponseDto>("Color fastness name cannot be empty.");

                var entity = new ColorFastness
                {
                    ColorFastnessName = dto.ColorFastnessName.Trim(),
                    CreatedBy         = userBioId,
                    CreatedDate       = DateTime.UtcNow,
                    IsDelete          = false
                };

                var result = await _repository.CreateAsync(entity);
                if (result.IsFailed)
                    return Result.Fail<ColorFastnessResponseDto>(result.Errors);

                return Result.Ok(MapToDto(result.Value));
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorFastnessResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<ColorFastnessResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.Select(MapToDto).ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ColorFastnessResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<ColorFastnessResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records.Select(MapToDto).ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ColorFastnessResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorFastnessResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<ColorFastnessResponseDto>("Color fastness not found.");

                return Result.Ok(MapToDto(entity));
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorFastnessResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorFastnessResponseDto>> UpdateAsync(int id, UpdateColorFastnessDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.ColorFastnessName))
                    return Result.Fail<ColorFastnessResponseDto>("Color fastness name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<ColorFastnessResponseDto>("Color fastness not found.");

                entity.ColorFastnessName = dto.ColorFastnessName.Trim();
                entity.UpdatedBy         = userBioId;
                entity.UpdateDate        = DateTime.UtcNow;

                var result = await _repository.UpdateAsync(entity);
                if (result.IsFailed)
                    return Result.Fail<ColorFastnessResponseDto>(result.Errors);

                return Result.Ok(MapToDto(entity));
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorFastnessResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<ColorFastnessResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<ColorFastnessResponseDto>("Color fastness not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var result = await _repository.UpdateAsync(entity);
                if (result.IsFailed)
                    return Result.Fail<ColorFastnessResponseDto>(result.Errors);

                return Result.Ok(MapToDto(entity));
            }
            catch (Exception ex)
            {
                return Result.Fail<ColorFastnessResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result> SoftDeleteAsync(int id, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail("Color fastness not found.");

                entity.IsDelete   = true;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var result = await _repository.UpdateAsync(entity);
                return result.IsFailed ? Result.Fail(result.Errors) : Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error: {ex.Message}");
            }
        }

        private static ColorFastnessResponseDto MapToDto(ColorFastness entity) =>
            new ColorFastnessResponseDto
            {
                ColorFastnessId   = entity.ColorFastnessId,
                ColorFastnessName = entity.ColorFastnessName,
                IsActive          = entity.IsActive
            };
    }
}