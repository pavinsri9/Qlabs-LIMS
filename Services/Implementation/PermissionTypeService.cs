using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.PermissionTypeDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class PermissionTypeService : IPermissionTypeService
    {
        private readonly IPermissionTypeRepository _permissionTypeRepository;

        public PermissionTypeService(IPermissionTypeRepository permissionTypeRepository)
        {
            _permissionTypeRepository = permissionTypeRepository;
        }

        public async Task<Result<PermissionTypeDto>> CreateAsync(CreatePermissionTypeDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Code))
                    return Result.Fail<PermissionTypeDto>("Permission code is required.");

                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<PermissionTypeDto>("Permission name is required.");

                var normalizedCode = dto.Code.Trim().ToUpperInvariant();

                if (await _permissionTypeRepository.ExistsCodeAsync(normalizedCode))
                    return Result.Fail<PermissionTypeDto>($"Permission type with code '{normalizedCode}' already exists.");

                var permissionType = new PermissionType
                {
                    Code = normalizedCode,
                    Name = dto.Name.Trim(),
                    IsActive = true,
                    CreatedBy = userBioId,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await _permissionTypeRepository.AddAsync(permissionType);
                if (result.IsFailed)
                    return Result.Fail<PermissionTypeDto>(result.Errors);

                return Result.Ok(ToDto(permissionType));
            }
            catch (Exception ex)
            {
                return Result.Fail<PermissionTypeDto>($"Unexpected error creating permission type: {ex.Message}");
            }
        }

        public async Task<Result<PermissionTypeDto>> GetByIdAsync(int id)
        {
            try
            {
                var item = await _permissionTypeRepository.GetByIdAsync(id);
                if (item == null)
                    return Result.Fail<PermissionTypeDto>("Permission type not found.");

                return Result.Ok(ToDto(item));
            }
            catch (Exception ex)
            {
                return Result.Fail<PermissionTypeDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<PermissionTypeDto>>> GetAllAsync()
        {
            try
            {
                var items = await _permissionTypeRepository.GetAllAsync();
                var dtoList = items.Select(ToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<PermissionTypeDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<PermissionTypeDto>>> GetDropdownAsync()
        {
            try
            {
                var items = await _permissionTypeRepository.GetAllActiveAsync();
                var dtoList = items.Select(ToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<PermissionTypeDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<PermissionTypeDto>> UpdateAsync(int id, UpdatePermissionTypeDto dto, int userBioId)
        {
            try
            {
                var item = await _permissionTypeRepository.GetByIdAsync(id);
                if (item == null)
                    return Result.Fail<PermissionTypeDto>("Permission type not found.");

                if (string.IsNullOrWhiteSpace(dto.Code))
                    return Result.Fail<PermissionTypeDto>("Permission code is required.");

                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<PermissionTypeDto>("Permission name is required.");

                var normalizedCode = dto.Code.Trim().ToUpperInvariant();

                if (await _permissionTypeRepository.ExistsCodeAsync(normalizedCode, id))
                    return Result.Fail<PermissionTypeDto>($"Permission type with code '{normalizedCode}' already exists.");

                item.Code = normalizedCode;
                item.Name = dto.Name.Trim();
                item.IsActive = dto.IsActive;
                item.UpdatedBy = userBioId;
                item.UpdateDate = DateTime.UtcNow;

                var result = await _permissionTypeRepository.UpdateAsync(item);
                if (result.IsFailed)
                    return Result.Fail<PermissionTypeDto>(result.Errors);

                return Result.Ok(ToDto(item));
            }
            catch (Exception ex)
            {
                return Result.Fail<PermissionTypeDto>($"Unexpected error updating permission type: {ex.Message}");
            }
        }

        public async Task<Result<PermissionTypeDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId)
        {
            try
            {
                var item = await _permissionTypeRepository.GetByIdAsync(id);
                if (item == null)
                    return Result.Fail<PermissionTypeDto>("Permission type not found.");

                item.IsActive = isActive ?? !item.IsActive;
                item.UpdatedBy = userBioId;
                item.UpdateDate = DateTime.UtcNow;

                var result = await _permissionTypeRepository.UpdateAsync(item);
                if (result.IsFailed)
                    return Result.Fail<PermissionTypeDto>(result.Errors);

                return Result.Ok(ToDto(item));
            }
            catch (Exception ex)
            {
                return Result.Fail<PermissionTypeDto>($"Unexpected error updating permission type status: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int id, int userBioId)
        {
            try
            {
                var item = await _permissionTypeRepository.GetByIdAsync(id);
                if (item == null)
                    return Result.Fail("Permission type not found.");

                if (await _permissionTypeRepository.IsReferencedAsync(id))
                    return Result.Fail("Cannot delete permission type because it is currently assigned to one or more roles.");

                item.IsDelete = true;
                item.IsActive = false;
                item.UpdatedBy = userBioId;
                item.UpdateDate = DateTime.UtcNow;

                var result = await _permissionTypeRepository.UpdateAsync(item);
                if (result.IsFailed)
                    return Result.Fail(result.Errors);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error deleting permission type: {ex.Message}");
            }
        }

        private static PermissionTypeDto ToDto(PermissionType item) => new()
        {
            Id = item.Id,
            Code = item.Code,
            Name = item.Name,
            IsActive = item.IsActive
        };
    }
}
