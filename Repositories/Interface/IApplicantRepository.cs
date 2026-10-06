using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.ApplicantDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IApplicantRepository
    {
        Task<Result<Applicant>> CreateAsync(Applicant entity);

        Task<IEnumerable<ApplicantResponseDto>> GetAllAsync();

        Task<IEnumerable<ApplicantResponseDto>> GetDropdownAsync();

        Task<ApplicantResponseDto?> GetByIdDtoAsync(int id);

        Task<Applicant?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(Applicant entity);

        Task<Result> SoftDeleteAsync(Applicant entity);
    }
}
