using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.SampleFieldDto;

namespace Qlabs.Services.Interface
{
    public interface ISampleFieldService
    {
        Task<Result<IEnumerable<SampleFieldResponseDto>>> GetAllAsync(bool includeInactive = false);
        Task<Result<SampleFieldResponseDto>> GetByIdAsync(int id);
        Task<Result<IEnumerable<SampleFieldResponseDto>>> GetFieldsByCategoryIdAsync(int categoryId);
        Task<Result<SampleFieldResponseDto>> CreateAsync(CreateSampleFieldDto dto, int userBioId);
        Task<Result> UpdateAsync(int id, UpdateSampleFieldDto dto, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
        Task<Result> ToggleStatusAsync(int id, bool? isActive, int userBioId);
    }
}

