using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.CustomerReviewDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ICustomerReviewRepository
    {
        Task<Result<CustomerReview>> CreateAsync(CustomerReview entity);

        Task<IEnumerable<CustomerReviewResponseDto>> GetAllAsync();

        Task<IEnumerable<CustomerReviewResponseDto>> GetDropdownAsync();

        Task<CustomerReviewResponseDto?> GetByIdDtoAsync(int id);

        /// <summary>Returns the raw entity for Update / SoftDelete operations.</summary>
        Task<CustomerReview?> GetByIdAsync(int id);

        Task<Result> UpdateAsync(CustomerReview entity);

        Task<Result> SoftDeleteAsync(CustomerReview entity);
    }
}