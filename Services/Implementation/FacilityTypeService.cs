using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.FacilityTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class FacilityTypeService : IFacilityTypeService
    {
        private readonly IFacilityTypeRepository _repository;

        public FacilityTypeService(IFacilityTypeRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //

        public async Task<Result<FacilityTypeResponseDto>> CreateAsync(CreateFacilityTypeDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<FacilityTypeResponseDto>("Facility type name cannot be empty.");

                if (dto.BioId <= 0)
                    return Result.Fail<FacilityTypeResponseDto>("BioId must be a valid positive number.");

                var entity = new FacilityType
                {
                    Facility      = dto.Facility,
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
                    return Result.Fail<FacilityTypeResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.FacilityTypeId);

                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<FacilityTypeResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<FacilityTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //

        public async Task<Result<List<FacilityTypeResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                return Result.Ok(records.ToList());
            }
            catch (Exception ex)
            {
                return Result.Fail<List<FacilityTypeResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //

        public async Task<Result<IEnumerable<FacilityTypeResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                return Result.Ok(records);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<FacilityTypeResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //

        public async Task<Result<FacilityTypeResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<FacilityTypeResponseDto>("Facility type not found.");

                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<FacilityTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //

        public async Task<Result<FacilityTypeResponseDto>> UpdateAsync(int id, UpdateFacilityTypeDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<FacilityTypeResponseDto>("Facility type name cannot be empty.");

                if (dto.BioId <= 0)
                    return Result.Fail<FacilityTypeResponseDto>("BioId must be a valid positive number.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<FacilityTypeResponseDto>("Facility type not found.");

                entity.Facility      = dto.Facility;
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
                    return Result.Fail<FacilityTypeResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<FacilityTypeResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<FacilityTypeResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<FacilityTypeResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<FacilityTypeResponseDto>("Facility type not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<FacilityTypeResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                return responseDto != null
                    ? Result.Ok(responseDto)
                    : Result.Fail<FacilityTypeResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<FacilityTypeResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Facility type not found.");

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
