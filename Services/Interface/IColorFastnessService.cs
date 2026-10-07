using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ColorFastnessDto;

namespace Qlabs.Services.Interface
{
    public interface IColorFastnessService
    {
        Task<Result<ColorFastnessResponseDto>> CreateAsync(CreateColorFastnessDto dto, int userBioId);
        Task<Result<List<ColorFastnessResponseDto>>> GetAllAsync();
        Task<Result<List<ColorFastnessResponseDto>>> GetDropdownAsync();
        Task<Result<ColorFastnessResponseDto>> GetByIdAsync(int id);
        Task<Result<ColorFastnessResponseDto>> UpdateAsync(int id, UpdateColorFastnessDto dto, int userBioId);
        Task<Result<ColorFastnessResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}