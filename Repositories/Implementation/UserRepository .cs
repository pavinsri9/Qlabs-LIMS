using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.API.Data;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Users>> CreateUserAsync(Users user)
        {
            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return Result.Ok(user);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<Users>($"Database error while creating user: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<Users>($"Unexpected error while creating user: {ex.Message}");
            }
        }

        public async Task<Users?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.userDepartments)
                .FirstOrDefaultAsync(u => u.UsersId == id && !u.IsDelete);
        }

        public async Task<Users?> GetByUserBioIdAsync(int userBioId)
        {
            try
            {    
                return await _context.Users
                    .Include(u => u.userDepartments)
                    .FirstOrDefaultAsync(u => u.UserBioId == userBioId && !u.IsDelete);
            }
            catch
            {
                return null ;
            }
        }

        public async Task<IEnumerable<Users>> GetAllUsersAsync(UserFilterDTO filterDTO)
        {
            var query = _context.Users
                .Include(u => u.userDepartments)
                .Where(u => !u.IsDelete)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterDTO.UserName))
            {
                query = query.Where(u => u.UserName.Contains(filterDTO.UserName));
            }

            if (filterDTO.Status.HasValue)
            {
                query = query.Where(u => u.Status == filterDTO.Status.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Result> UpdateAsync(Users user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while updating user: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while updating user: {ex.Message}");
            }
        }

        // public Task<Users?> GetAllUserNameListAsync()
        // {
            
        // }

    }
}