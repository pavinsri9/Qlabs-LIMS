using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LevelDto;
using Qlabs_Api_main.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ILevelRepository
    {
        Task<Result<Level>> CreateAsync(Level entity);

        Task<IEnumerable<LevelResponseDto>> GetAllAsync();

        Task<IEnumerable<LevelResponseDto>> GetDropdownAsync();

        Task<LevelResponseDto?> GetByIdDtoAsync(int id);

        Task<Level?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(Level entity);

        Task<Result> SoftDeleteAsync(Level entity);
    }
}

