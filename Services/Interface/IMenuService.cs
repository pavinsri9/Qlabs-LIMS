using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IMenuService
    {
        Task<Result<MenuDto>> CreateAsync(CreateMenuDto dto, int UserBioId);
        Task<Result<MenuDto>> GetByIdAsync(int menuId);
        Task<Result<IEnumerable<MenuDto>>> GetAllAsync(MenuFilterDto filter);
        Task<Result<MenuDto>> UpdateAsync(int menuId, UpdateMenuDto dto, int UserBioId);
        Task<Result> DeleteAsync(int menuId, int UserBioId);
        Task<Result<List<MenuTreeDto>>> GetMenuTreeForRoleAsync(int roleId);
    }
}
