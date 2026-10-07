using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.PrintTypeDto;

namespace Qlabs.Services.Interface
{
    public interface IPrintTypeService
    {
        Task<Result<PrintTypeResponseDto>> CreateAsync(CreatePrintTypeDto dto, int userBioId);

        Task<Result<List<PrintTypeResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<PrintTypeResponseDto>>> GetDropdownAsync();

        Task<Result<PrintTypeResponseDto>> GetByIdAsync(int id);

        Task<Result<PrintTypeResponseDto>> UpdateAsync(int id, UpdatePrintTypeDto dto, int userBioId);

        Task<Result<PrintTypeResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}
