using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.API.Data;
using Qlabs.API.Models.Entites;
using Qlabs.Models.DTOs;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Role>> AddAsync(Role role)
        {
            try
            {
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
                return Result.Ok(role);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Role>($"Database error while creating role: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Role>($"Unexpected error while creating role: {ex.Message}");
            }
        }

        public async Task<Role?> GetByIdAsync(int roleId)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == roleId && !r.IsDelete);
        }

        public async Task<IEnumerable<Role>> GetAllAsync(RoleFilterDto filterDto)
        {
            var query = _context.Roles
                .Where(r => !r.IsDelete)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterDto.RoleName))
            {
                query = query.Where(r => r.RoleName.Contains(filterDto.RoleName));
            }

            if (filterDto.IsActive.HasValue)
            {
                query = query.Where(r => r.IsActive == filterDto.IsActive.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Qlabs.Models.DTOs.RoleDTO.RoleDropdownDto>> GetDropdownAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .Where(r => !r.IsDelete && r.IsActive)
                .OrderBy(r => r.RoleName)
                .Select(r => new Qlabs.Models.DTOs.RoleDTO.RoleDropdownDto
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName
                })
                .ToListAsync();
        }

        public async Task<Result> UpdateAsync(Role role)
        {
            try
            {
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while updating role: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while updating role: {ex.Message}");
            }
        }
    }
}