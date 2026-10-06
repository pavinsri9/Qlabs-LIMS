using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.PrintTypeDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IPrintTypeRepository
    {
        Task<Result<PrintType>> CreateAsync(PrintType entity);

        Task<IEnumerable<PrintTypeResponseDto>> GetAllAsync();

        Task<IEnumerable<PrintTypeResponseDto>> GetDropdownAsync();

        Task<PrintTypeResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<PrintType?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(PrintType entity);

        Task<Result> SoftDeleteAsync(PrintType entity);
    }
}
