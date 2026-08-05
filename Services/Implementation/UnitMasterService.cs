using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.UnitMasterDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class UnitMasterService : IUnitMasterService
    {
        private readonly IUnitMasterRepository _repository;

        public UnitMasterService(IUnitMasterRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<UnitMasterResponseDto>> CreateAsync(CreateUnitMasterDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.UnitName))
                    return Result.Fail<UnitMasterResponseDto>("Unit name cannot be empty.");

                var entity = new UnitMaster
                {
                    UnitName = dto.UnitName.Trim(),
                    Symbol = dto.Symbol.Trim(),
                    CreatedBy = userBioId,
                    CreatedDate = DateTime.UtcNow,
                    IsDelete = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<UnitMasterResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.PId);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<UnitMasterResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<UnitMasterResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<Result<List<UnitMasterResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<UnitMasterResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //
        public async Task<Result<UnitMasterResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);
                if (record == null)
                    return Result.Fail<UnitMasterResponseDto>("Unit not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<UnitMasterResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result<UnitMasterResponseDto>> UpdateAsync(int id, UpdateUnitMasterDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.UnitName))
                    return Result.Fail<UnitMasterResponseDto>("Unit name cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<UnitMasterResponseDto>("Unit not found.");

                entity.UnitName = dto.UnitName.Trim();
                entity.Symbol = dto.Symbol.Trim();
                entity.UpdatedBy = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<UnitMasterResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<UnitMasterResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<UnitMasterResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Unit not found.");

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
