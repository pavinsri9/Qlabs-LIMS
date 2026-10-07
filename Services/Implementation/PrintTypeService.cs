using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.PrintTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class PrintTypeService : IPrintTypeService
    {
        private readonly IPrintTypeRepository _repository;

        public PrintTypeService(IPrintTypeRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<PrintTypeResponseDto>> CreateAsync(CreatePrintTypeDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.PrintTyp))
                    return Result.Fail<PrintTypeResponseDto>("Print type cannot be empty.");

                var entity = new PrintType
                {
                    PrintTyp    = dto.PrintTyp.Trim(),
                    IsActive    = dto.IsActive,
                    CreatedBy   = userBioId,
                    CreatedDate = DateTime.UtcNow,
                    IsDelete    = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<PrintTypeResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.Id);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<PrintTypeResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<PrintTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<PrintTypeResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<PrintTypeResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<Result<IEnumerable<PrintTypeResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<PrintTypeResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<PrintTypeResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<PrintTypeResponseDto>("Print type not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<PrintTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<PrintTypeResponseDto>> UpdateAsync(int id, UpdatePrintTypeDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.PrintTyp))
                    return Result.Fail<PrintTypeResponseDto>("Print type cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<PrintTypeResponseDto>("Print type not found.");

                entity.PrintTyp   = dto.PrintTyp.Trim();
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<PrintTypeResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<PrintTypeResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<PrintTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<PrintTypeResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<PrintTypeResponseDto>("Print type not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<PrintTypeResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<PrintTypeResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<PrintTypeResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Print type not found.");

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
