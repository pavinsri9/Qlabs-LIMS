using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ColorClassificationDto;

namespace Qlabs.Services.Interface
{
    public interface IColorClassificationService
    {
        Task<Result<ColorClassificationResponseDto>> CreateAsync(CreateColorClassificationDto dto, int userBioId);

        Task<Result<List<ColorClassificationResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<ColorClassificationResponseDto>>> GetDropdownAsync();

        Task<Result<ColorClassificationResponseDto>> GetByIdAsync(int id);

        Task<Result<ColorClassificationResponseDto>> UpdateAsync(int id, UpdateColorClassificationDto dto, int userBioId);

        Task<Result<ColorClassificationResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
