using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.DivisionDto;

namespace Qlabs.Services.Interface
{
    public interface IDivisionService
    {
        Task<Result<DivisionResponseDto>> CreateAsync(CreateDivisionDto dto, int userBioId);

        Task<Result<List<DivisionResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<DivisionResponseDto>>> GetDropdownAsync();

        Task<Result<DivisionResponseDto>> GetByIdAsync(int id);

        Task<Result<DivisionResponseDto>> UpdateAsync(int id, UpdateDivisionDto dto, int userBioId);

        Task<Result<DivisionResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
