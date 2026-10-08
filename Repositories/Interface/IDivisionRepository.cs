using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.DivisionDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IDivisionRepository
    {
        Task<Result<Division>> CreateAsync(Division entity);

        Task<IEnumerable<DivisionResponseDto>> GetAllAsync();

        Task<IEnumerable<DivisionResponseDto>> GetDropdownAsync();

        Task<DivisionResponseDto?> GetByIdDtoAsync(int id);

        Task<Division?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(Division entity);

        Task<Result> SoftDeleteAsync(Division entity);
    }
}
