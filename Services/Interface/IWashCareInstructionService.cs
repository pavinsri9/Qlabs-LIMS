using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.WashCareInstructionDto;

namespace Qlabs.Services.Interface
{
    public interface IWashCareInstructionService
    {
        Task<Result<WashCareInstructionResponseDto>> CreateAsync(CreateWashCareInstructionDto dto, int userBioId);
        Task<Result<List<WashCareInstructionResponseDto>>> GetAllAsync();
        Task<Result<List<WashCareInstructionResponseDto>>> GetDropdownAsync(int? groupId = null);
        Task<Result<WashCareInstructionResponseDto>> GetByIdAsync(int id);
        Task<Result<WashCareInstructionResponseDto>> UpdateAsync(int id, UpdateWashCareInstructionDto dto, int userBioId);
        Task<Result<WashCareInstructionResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
