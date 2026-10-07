using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.WashCareInstructionDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class WashCareInstructionService : IWashCareInstructionService
    {
        private readonly IWashCareInstructionRepository _repository;

        public WashCareInstructionService(IWashCareInstructionRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<WashCareInstructionResponseDto>> CreateAsync(CreateWashCareInstructionDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.WashCareInstructionName))
                    return Result.Fail<WashCareInstructionResponseDto>("Wash care instruction name cannot be empty.");

                var entity = new WashCareInstruction
                {
                    WashCareInstructionName = dto.WashCareInstructionName.Trim(),
                    GroupId                  = dto.GroupId,
                    CreatedBy                = userBioId,
                    CreatedDate              = DateTime.UtcNow,
                    IsDelete                 = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<WashCareInstructionResponseDto>(createResult.Errors);

                return Result.Ok(MapToDto(createResult.Value));
            }
            catch (Exception ex)
            {
                return Result.Fail<WashCareInstructionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<WashCareInstructionResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.Select(MapToDto).ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<WashCareInstructionResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<WashCareInstructionResponseDto>>> GetDropdownAsync(int? groupId = null)
        {
            try
            {
                var records = await _repository.GetDropdownAsync(groupId);
                return Result.Ok(records.Select(MapToDto).ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<WashCareInstructionResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<WashCareInstructionResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdAsync(id);

                if (record == null)
                    return Result.Fail<WashCareInstructionResponseDto>("Wash care instruction not found.");

                return Result.Ok(MapToDto(record));
            }
            catch (Exception ex)
            {
                return Result.Fail<WashCareInstructionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<WashCareInstructionResponseDto>> UpdateAsync(int id, UpdateWashCareInstructionDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.WashCareInstructionName))
                    return Result.Fail<WashCareInstructionResponseDto>("Wash care instruction name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<WashCareInstructionResponseDto>("Wash care instruction not found.");

                entity.WashCareInstructionName = dto.WashCareInstructionName.Trim();
                entity.GroupId                  = dto.GroupId;
                entity.UpdatedBy                = userBioId;
                entity.UpdateDate               = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<WashCareInstructionResponseDto>(updateResult.Errors);

                return Result.Ok(MapToDto(entity));
            }
            catch (Exception ex)
            {
                return Result.Fail<WashCareInstructionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<WashCareInstructionResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<WashCareInstructionResponseDto>("Wash care instruction not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<WashCareInstructionResponseDto>(updateResult.Errors);

                return Result.Ok(MapToDto(entity));
            }
            catch (Exception ex)
            {
                return Result.Fail<WashCareInstructionResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Wash care instruction not found.");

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

        // ------------------------------------------------------------------ //
        //  PRIVATE HELPER
        // ------------------------------------------------------------------ //

        private static WashCareInstructionResponseDto MapToDto(WashCareInstruction entity) =>
            new WashCareInstructionResponseDto
            {
                WashCareInstructionId   = entity.WashCareInstructionId,
                GroupId                 = entity.GroupId,
                WashCareInstructionName = entity.WashCareInstructionName,
                IsActive                = entity.IsActive
            };
    }
}
