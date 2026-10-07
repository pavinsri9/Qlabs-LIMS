using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.API.Models.Entites;
using Qlabs.Models.DTOs;
using Qlabs.Repositories.Interface;
using FluentResults;

namespace Qlabs.Services.Implementation;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<Result> CreateRoleAsync(CreateRoleDTOs dto, int UserBioId)
    {
        try
        {
            var role = new Role
            {
                RoleName    = dto.RoleName,
                CreatedBy   = UserBioId,
                CreatedDate = DateTime.UtcNow,
                IsActive    = true
            };

            var result = await _roleRepository.AddAsync(role);
            if (result.IsFailed)
            {
                return Result.Fail(result.Errors);
            }

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result<RoleDto>> GetByIdAsync(int roleId)
    {
        try
        {
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role == null)
                return Result.Fail<RoleDto>("Role not found");

            return Result.Ok(new RoleDto
            {
                RoleId   = role.RoleId,
                RoleName = role.RoleName,
                IsActive = role.IsActive
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<RoleDto>($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<RoleDto>>> RoleFilterAsync(RoleFilterDto filterDto)
    {
        try
        {
            var roles = await _roleRepository.GetAllAsync(filterDto);

            var dtoList = roles.Select(r => new RoleDto
            {
                RoleId   = r.RoleId,
                RoleName = r.RoleName,
                IsActive = r.IsActive
            }).ToList();

            return Result.Ok<IEnumerable<RoleDto>>(dtoList);
        }
        catch (Exception ex)
        {
            return Result.Fail<IEnumerable<RoleDto>>($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<Qlabs.Models.DTOs.RoleDTO.RoleDropdownDto>>> GetDropdownAsync()
    {
        try
        {
            var dropdownList = await _roleRepository.GetDropdownAsync();
            return Result.Ok(dropdownList);
        }
        catch (Exception ex)
        {
            return Result.Fail<IEnumerable<Qlabs.Models.DTOs.RoleDTO.RoleDropdownDto>>($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result<RoleDto>> UpdateRoleAsync(int roleId, RoleDto udto, int UserBioId)
    {
        try
        {
            var existingRole = await _roleRepository.GetByIdAsync(roleId);

            if (existingRole == null)
            {
                return Result.Fail<RoleDto>("Role not found");
            }

            existingRole.RoleName   = udto.RoleName;
            existingRole.IsActive   = udto.IsActive;
            existingRole.UpdatedBy  = UserBioId;
            existingRole.UpdateDate = DateTime.UtcNow;

            var result = await _roleRepository.UpdateAsync(existingRole);
            if (result.IsFailed)
            {
                return Result.Fail<RoleDto>(result.Errors);
            }

            return Result.Ok(new RoleDto
            {
                RoleId   = existingRole.RoleId,
                RoleName = existingRole.RoleName,
                IsActive = existingRole.IsActive
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<RoleDto>($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result<RoleDto>> UpdateStatusAsync(int roleId, bool? isActive, int UserBioId)
    {
        try
        {
            var existingRole = await _roleRepository.GetByIdAsync(roleId);
            if (existingRole == null)
                return Result.Fail<RoleDto>("Role not found");

            existingRole.IsActive   = isActive ?? !existingRole.IsActive;
            existingRole.UpdatedBy  = UserBioId;
            existingRole.UpdateDate = DateTime.UtcNow;

            var result = await _roleRepository.UpdateAsync(existingRole);
            if (result.IsFailed)
                return Result.Fail<RoleDto>(result.Errors);

            return Result.Ok(new RoleDto
            {
                RoleId   = existingRole.RoleId,
                RoleName = existingRole.RoleName,
                IsActive = existingRole.IsActive
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<RoleDto>($"Unexpected error: {ex.Message}");
        }
    }

    public async Task<Result> DeleteRoleAsync(int roleId, int UserBioId)
    {
        try
        {
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role == null)
                return Result.Fail("Role not found");

            role.IsDelete   = true;
            role.UpdateDate = DateTime.UtcNow;
            role.UpdatedBy  = UserBioId;

            var result = await _roleRepository.UpdateAsync(role);
            if (result.IsFailed)
            {
                return Result.Fail(result.Errors);
            }

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Unexpected error: {ex.Message}");
        }
    }
}