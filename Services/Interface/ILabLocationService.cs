using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.LabLocationDto;

namespace Qlabs.Services.Interface
{
    public interface ILabLocationService
    {
        Task<Result<LabLocationResponseDto>> CreateAsync(CreateLabLocationDto dto, int userBioId);

        Task<Result<List<LabLocationResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<LabLocationResponseDto>>> GetDropdownAsync();

        Task<Result<LabLocationResponseDto>> GetByIdAsync(int id);

        Task<Result<LabLocationResponseDto>> UpdateAsync(int id, UpdateLabLocationDto dto, int userBioId);

        Task<Result<LabLocationResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
