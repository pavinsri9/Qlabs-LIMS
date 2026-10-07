using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LabLocationDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class LabLocationService : ILabLocationService
    {
        private readonly ILabLocationRepository _repository;
        private readonly IInternalAPIService _internalApiService;

        public LabLocationService(ILabLocationRepository repository, IInternalAPIService internalApiService)
        {
            _repository = repository;
            _internalApiService = internalApiService;
        }

        // ------------------------------------------------------------------ //
        //  CREATE
        // ------------------------------------------------------------------ //
        public async Task<Result<LabLocationResponseDto>> CreateAsync(CreateLabLocationDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.LabName))
                    return Result.Fail<LabLocationResponseDto>("Lab name cannot be empty.");

                if (string.IsNullOrWhiteSpace(dto.Email))
                    return Result.Fail<LabLocationResponseDto>("Email cannot be empty.");

                var entity = new LabLocation
                {
                    LabName          = dto.LabName.Trim(),
                    ShortCode        = dto.ShortCode?.Trim(),
                    ConcernId        = dto.ConcernId,
                    ConcernAddressId = dto.ConcernAddressId,
                    Email            = dto.Email.Trim(),
                    Phone            = dto.Phone?.Trim(),
                    Mobile           = dto.Mobile?.Trim(),
                    Fax              = dto.Fax?.Trim(),
                    IsActive         = dto.IsActive,
                    CreatedBy        = userBioId,
                    CreatedDate      = DateTime.UtcNow,
                    IsDelete         = false
                };

                var createResult = await _repository.CreateAsync(entity);
                if (createResult.IsFailed)
                    return Result.Fail<LabLocationResponseDto>(createResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(createResult.Value.LabLocationId);
                if (responseDto != null)
                {
                    await EnrichDtoAsync(responseDto);
                    return Result.Ok(responseDto);
                }

                return Result.Fail<LabLocationResponseDto>("Record created but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LabLocationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET ALL
        // ------------------------------------------------------------------ //
        public async Task<Result<List<LabLocationResponseDto>>> GetAllAsync()
        {
            try
            {
                var records = await _repository.GetAllAsync();
                var list = records.ToList();
                await EnrichDtosAsync(list);
                return Result.Ok(list);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<LabLocationResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET DROPDOWN
        // ------------------------------------------------------------------ //
        public async Task<Result<IEnumerable<LabLocationResponseDto>>> GetDropdownAsync()
        {
            try
            {
                var records = await _repository.GetDropdownAsync();
                var list = records.ToList();
                await EnrichDtosAsync(list);
                return Result.Ok<IEnumerable<LabLocationResponseDto>>(list);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<LabLocationResponseDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  GET BY ID
        // ------------------------------------------------------------------ //
        public async Task<Result<LabLocationResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                var record = await _repository.GetByIdDtoAsync(id);

                if (record == null)
                    return Result.Fail<LabLocationResponseDto>("Lab location not found.");

                await EnrichDtoAsync(record);
                return Result.Ok(record);
            }
            catch (Exception ex)
            {
                return Result.Fail<LabLocationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ //
        //  UPDATE
        // ------------------------------------------------------------------ //
        public async Task<Result<LabLocationResponseDto>> UpdateAsync(int id, UpdateLabLocationDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.LabName))
                    return Result.Fail<LabLocationResponseDto>("Lab name cannot be empty.");

                if (string.IsNullOrWhiteSpace(dto.Email))
                    return Result.Fail<LabLocationResponseDto>("Email cannot be empty.");

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<LabLocationResponseDto>("Lab location not found.");

                entity.LabName          = dto.LabName.Trim();
                entity.ShortCode        = dto.ShortCode?.Trim();
                entity.ConcernId        = dto.ConcernId;
                entity.ConcernAddressId = dto.ConcernAddressId;
                entity.Email            = dto.Email.Trim();
                entity.Phone            = dto.Phone?.Trim();
                entity.Mobile           = dto.Mobile?.Trim();
                entity.Fax              = dto.Fax?.Trim();
                if (dto.IsActive.HasValue)
                    entity.IsActive = dto.IsActive.Value;
                entity.UpdatedBy        = userBioId;
                entity.UpdateDate       = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<LabLocationResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                if (responseDto != null)
                {
                    await EnrichDtoAsync(responseDto);
                    return Result.Ok(responseDto);
                }

                return Result.Fail<LabLocationResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LabLocationResponseDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<LabLocationResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return Result.Fail<LabLocationResponseDto>("Lab location not found.");

                entity.IsActive   = isActive ?? !entity.IsActive;
                entity.UpdatedBy  = userBioId;
                entity.UpdateDate = DateTime.UtcNow;

                var updateResult = await _repository.UpdateAsync(entity);
                if (updateResult.IsFailed)
                    return Result.Fail<LabLocationResponseDto>(updateResult.Errors);

                var responseDto = await _repository.GetByIdDtoAsync(id);
                if (responseDto != null)
                {
                    await EnrichDtoAsync(responseDto);
                    return Result.Ok(responseDto);
                }

                return Result.Fail<LabLocationResponseDto>("Record updated but could not be retrieved.");
            }
            catch (Exception ex)
            {
                return Result.Fail<LabLocationResponseDto>($"Unexpected error: {ex.Message}");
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
                    return Result.Fail("Lab location not found.");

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

        // ------------------------------------------------------------------ //
        //  PRIVATE ENRICHMENT HELPERS
        // ------------------------------------------------------------------ //
        private async Task EnrichDtoAsync(LabLocationResponseDto dto)
        {
            if (dto == null) return;

            try
            {
                var concernsResult = await _internalApiService.GetConcernDetailsAsync();
                if (concernsResult.IsSuccess && concernsResult.Value != null)
                {
                    var match = concernsResult.Value.FirstOrDefault(c => c.ConcernId == dto.ConcernId);
                    if (match != null)
                    {
                        dto.ConcernName = !string.IsNullOrWhiteSpace(match.ConcernName)
                            ? match.ConcernName
                            : match.DisplayName;
                    }
                }
            }
            catch { }

            try
            {
                var addressResult = await _internalApiService.GetConcernAddressAsync(dto.ConcernId, dto.ConcernAddressId);
                if (addressResult.IsSuccess && addressResult.Value != null)
                {
                    var match = addressResult.Value.FirstOrDefault(a => a.AddressId == dto.ConcernAddressId);
                    if (match != null)
                    {
                        dto.ConcernAddress = match.FullAddress;
                    }
                }
            }
            catch { }
        }

        private async Task EnrichDtosAsync(List<LabLocationResponseDto> dtos)
        {
            if (dtos == null || !dtos.Any()) return;

            List<Qlabs.Models.DTOs.ConcernDetailsDto>? concerns = null;
            try
            {
                var concernsResult = await _internalApiService.GetConcernDetailsAsync();
                if (concernsResult.IsSuccess)
                    concerns = concernsResult.Value;
            }
            catch { }

            foreach (var dto in dtos)
            {
                if (concerns != null)
                {
                    var match = concerns.FirstOrDefault(c => c.ConcernId == dto.ConcernId);
                    if (match != null)
                    {
                        dto.ConcernName = !string.IsNullOrWhiteSpace(match.ConcernName)
                            ? match.ConcernName
                            : match.DisplayName;
                    }
                }

                try
                {
                    var addressResult = await _internalApiService.GetConcernAddressAsync(dto.ConcernId, dto.ConcernAddressId);
                    if (addressResult.IsSuccess && addressResult.Value != null)
                    {
                        var match = addressResult.Value.FirstOrDefault(a => a.AddressId == dto.ConcernAddressId);
                        if (match != null)
                        {
                            dto.ConcernAddress = match.FullAddress;
                        }
                    }
                }
                catch { }
            }
        }
    }
}

