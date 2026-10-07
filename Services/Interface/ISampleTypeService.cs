using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.SampleTypeDto;

namespace Qlabs.Services.Interface
{
    public interface ISampleTypeService
    {
        Task<Result<SampleTypeResponseDto>> CreateAsync(CreateSampleTypeDto dto, int userBioId);

        Task<Result<List<SampleTypeResponseDto>>> GetAllAsync();

        Task<Result<List<SampleTypeResponseDto>>> GetDropdownAsync();

        Task<Result<SampleTypeResponseDto>> GetByIdAsync(int id);

        Task<Result<SampleTypeResponseDto>> UpdateAsync(int id, UpdateSampleTypeDto dto, int userBioId);

        Task<Result<SampleTypeResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
