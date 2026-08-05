using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IMenuRepository
    {
        Task<Result<Menu>> AddAsync(Menu menu);
        Task<Menu?> GetByIdAsync(long menuId);
        Task<IEnumerable<Menu>> GetAllAsync(MenuFilterDto filter);
        Task<List<Menu>> GetAllActiveAsync();
        Task<bool> HasChildrenAsync(long menuId);
        Task<Result> UpdateAsync(Menu menu);
    }
}
