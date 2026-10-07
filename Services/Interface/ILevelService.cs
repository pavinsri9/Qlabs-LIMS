using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LevelDto;

namespace Qlabs.Services.Interface
{
    public interface ILevelService
    {
        Task<Result<LevelResponseDto>> CreateAsync(CreateLevelDto dto, int userBioId);

        Task<Result<List<LevelResponseDto>>> GetAllAsync();

        Task<Result<List<LevelResponseDto>>> GetDropdownAsync();

        Task<Result<LevelResponseDto>> GetByIdAsync(int id);

        Task<Result<LevelResponseDto>> UpdateAsync(int id, UpdateLevelDto dto, int userBioId);

        Task<Result<LevelResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
