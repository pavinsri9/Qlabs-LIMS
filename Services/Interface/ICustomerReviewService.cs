using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.CustomerReviewDto;

namespace Qlabs.Services.Interface
{
    public interface ICustomerReviewService
    {
        Task<Result<CustomerReviewResponseDto>> CreateAsync(CreateCustomerReviewDto dto, int userBioId);

        Task<Result<List<CustomerReviewResponseDto>>> GetAllAsync();

        Task<Result<IEnumerable<CustomerReviewResponseDto>>> GetDropdownAsync();

        Task<Result<CustomerReviewResponseDto>> GetByIdAsync(int id);

        Task<Result<CustomerReviewResponseDto>> UpdateAsync(int id, UpdateCustomerReviewDto dto, int userBioId);

        Task<Result<CustomerReviewResponseDto>> UpdateStatusAsync(int id, bool? isActive, int userBioId);

        Task<Result> SoftDeleteAsync(int id, int userBioId);
    }
}