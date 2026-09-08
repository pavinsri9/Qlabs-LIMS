using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using FluentResults;

namespace Qlabs.Services.Implementation
{
    public class RoleMappingService : IRoleMappingService
    {
        private readonly IRoleMappingRepository _roleMappingRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRepository;

        public RoleMappingService(
            IRoleMappingRepository roleMappingRepository,
            IRoleRepository roleRepository,
            IUserRepository userRepository)
        {
            _roleMappingRepository = roleMappingRepository;
            _roleRepository = roleRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<IEnumerable<RoleMappingDto>>> GetAllAsync()
        {
            try
            {
                var mappings = await _roleMappingRepository.GetAllAsync();
                var dtoList = mappings.Select(MapToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<RoleMappingDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<RoleMappingDto>> GetByUserAndRoleIdAsync(int userId, int roleId)
        {
            try
            {
                var mapping = await _roleMappingRepository.GetByUserAndRoleIdAsync(userId, roleId);
                if (mapping == null)
                {
                    return Result.Fail<RoleMappingDto>("Role mapping not found");
                }
                return Result.Ok(MapToDto(mapping));
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMappingDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<RoleMappingDto>>> GetUserRoleMappingsAsync(int userId)
        {
            try
            {
                var result = await _roleMappingRepository.GetByUserIdAsync(userId);
                var dtoList = result.Select(MapToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<RoleMappingDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<RoleMappingDto>> GetUserRoleAsync(int userId)
        {
            try
            {
                var result = await _roleMappingRepository.GetByUserIdFirstAsync(userId);
                if (result == null)
                    return Result.Fail<RoleMappingDto>("Role mapping not found");
                return Result.Ok(MapToDto(result));
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMappingDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<RoleMappingDto>> AssignRoleAsync(int userId, int roleId, int userBioId = 0)
        {
            try
            {
                // Validate that the user exists
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return Result.Fail<RoleMappingDto>($"User with ID {userId} does not exist.");
                }

                // Validate that the role exists
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                {
                    return Result.Fail<RoleMappingDto>($"Role with ID {roleId} does not exist.");
                }

                // Check if a mapping already exists for this user (including soft-deleted)
                var existing = await _roleMappingRepository.GetByUserIdIncludingDeletedAsync(userId);

                if (existing != null)
                {
                    // Update the existing role assignment (and undelete if it was deleted)
                    existing.RoleId     = roleId;
                    existing.IsDelete   = false;
                    existing.UpdatedBy  = userBioId;
                    existing.UpdateDate = DateTime.UtcNow;

                    var updateResult = await _roleMappingRepository.UpdateAsync(existing);
                    if (updateResult.IsFailed)
                    {
                        return Result.Fail<RoleMappingDto>(updateResult.Errors);
                    }

                    // Reload with relations for DTO
                    var reloaded = await _roleMappingRepository.GetByIdAsync(existing.Id);
                    return Result.Ok(MapToDto(reloaded ?? existing));
                }

                // Create a new role mapping
                var roleMapping = new RoleMapping
                {
                    UserId      = userId,
                    RoleId      = roleId,
                    IsDelete    = false,
                    CreatedBy   = userBioId,
                    CreatedDate = DateTime.UtcNow
                };

                var createResult = await _roleMappingRepository.CreateAsync(roleMapping);
                if (createResult.IsFailed)
                {
                    return Result.Fail<RoleMappingDto>(createResult.Errors);
                }

                var newlyCreated = await _roleMappingRepository.GetByIdAsync(roleMapping.Id);
                return Result.Ok(MapToDto(newlyCreated ?? roleMapping));
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMappingDto>($"Unexpected error mapping role: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int id, int userBioId = 0)
        {
            try
            {
                return await _roleMappingRepository.DeleteAsync(id, userBioId);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error deleting role mapping: {ex.Message}");
            }
        }

        private static RoleMappingDto MapToDto(RoleMapping rm) => new()
        {
            Id        = rm.Id,
            UserId    = rm.UserId,
            RoleId    = rm.RoleId,
            UserName  = rm.user?.UserName,
            UserBioId = rm.user?.UserBioId,
            RoleName  = rm.role?.RoleName
        };
    }
}
