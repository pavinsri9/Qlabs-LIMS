using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.DivisionDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class DivisionService : IDivisionService
    {
        private readonly IDivisionRepository _repository;

        public DivisionService(IDivisionRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<DivisionResponseDto>> CreateAsync(CreateDivisionDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<DivisionResponseDto>("Division name cannot be empty.");

                if (dto.BioId <= 0)
                    return Result.Fail<DivisionResponseDto>("BioId must be a valid positive number.");

                var entity = new Division
                {
                    Category      = dto.Category,
                    BioId         = dto.BioId,
                    Name          = dto.Name.Trim(),
                    ContactPerson = string.IsNullOrWhiteSpace(dto.ContactPerson) ? null : dto.ContactPerson.Trim(),
                    Email         = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                    PhoneNumber   = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim(),
                    IsActive      = dto.IsActive,
                    CreatedBy     = userBioId,
                    CreatedDate   = DateTime.UtcNow,
                    IsDelete      = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<DivisionResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.DivisionId);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<DivisionResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<DivisionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<DivisionResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<DivisionResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<Result<IEnumerable<DivisionResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<DivisionResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<DivisionResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<DivisionResponseDto>("Division not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<DivisionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<DivisionResponseDto>> UpdateAsync(int id, UpdateDivisionDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<DivisionResponseDto>("Division name cannot be empty.");

                if (dto.BioId <= 0)
                    return Result.Fail<DivisionResponseDto>("BioId must be a valid positive number.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<DivisionResponseDto>("Division not found.");

                entity.Category      = dto.Category;
                entity.BioId         = dto.BioId;
                entity.Name          = dto.Name.Trim();
                entity.ContactPerson = string.IsNullOrWhiteSpace(dto.ContactPerson) ? null : dto.ContactPerson.Trim();
                entity.Email         = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
                entity.PhoneNumber   = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy     = userBioId;
                entity.UpdateDate    = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<DivisionResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<DivisionResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<DivisionResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<DivisionResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<DivisionResponseDto>("Division not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<DivisionResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<DivisionResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<DivisionResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Division not found.");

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
