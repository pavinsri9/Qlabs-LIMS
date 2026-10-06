using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ApplicantDto;

namespace Qlabs.Services.Interface
{
    public interface IApplicantService
    {
        Task<Result<ApplicantResponseDto>> CreateAsync(CreateApplicantDto dto, int userBioId);

        Task<Result<List<ApplicantResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<ApplicantResponseDto>>> GetDropdownAsync();

        Task<Result<ApplicantResponseDto>> GetByIdAsync(int id);

        Task<Result<ApplicantResponseDto>> UpdateAsync(int id, UpdateApplicantDto dto, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
