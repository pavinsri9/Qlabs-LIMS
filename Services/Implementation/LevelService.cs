using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LevelDto;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using Qlabs_Api_main.Models.Entity;

namespace Qlabs.Services.Implementation
{
    public class LevelService : ILevelService
    {
        private readonly ILevelRepository _repository;

        public LevelService(ILevelRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<LevelResponseDto>> CreateAsync(CreateLevelDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.LevelName))
                    return Result.Fail<LevelResponseDto>("Level name cannot be empty.");

                var entity = new Level
                {
                    LevelName   = dto.LevelName.Trim(),
                    CreatedBy   = userBioId,
                    CreatedDate = DateTime.UtcNow,
                    IsDelete    = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<LevelResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.LevelId);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<LevelResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LevelResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<Result<List<LevelResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<LevelResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<LevelResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<LevelResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //
        public async Task<Result<LevelResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<LevelResponseDto>("Level not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<LevelResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result<LevelResponseDto>> UpdateAsync(int id, UpdateLevelDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.LevelName))
                    return Result.Fail<LevelResponseDto>("Level name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<LevelResponseDto>("Level not found.");

                entity.LevelName  = dto.LevelName.Trim();
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<LevelResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<LevelResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LevelResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<LevelResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<LevelResponseDto>("Level not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<LevelResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<LevelResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LevelResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Level not found.");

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
