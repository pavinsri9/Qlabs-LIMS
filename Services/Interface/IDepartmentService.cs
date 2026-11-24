using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IInternalAPIService
    {
        Task<Result<List<DepartmentDto>>> GetDepartmentsAsync();
        Task<Result<List<OrderSheetJobNoDto>>> GetOrderSheetJobNoListAsync();
        Task<Result<List<FabricDetailsDto>>> GetFabricDetailsAsync(string jobId);
        Task<Result<OrderComboResponseDto>> GetOrderComboAsync(string jobId, string jobNoId, string fabricId);
        Task<Result<JobNumberDto>> GetJobNumberAsync(string jobId);
        // Task<Result<List<BatchNoDto>>> GetBatchNoAsync();
        Task<Result<UserDetailsDto>> GetNameByBioIdAsync(int userBioId);
        Task<Result<List<ConcernDetailsDto>>> GetConcernDetailsAsync();
        Task<Result<List<ConcernAddressDto>>> GetConcernAddressAsync(int? concernId = null, int? concernAddressId = null);
        Task<Result<List<WashCareImageItemDto>>> GetWashCareImagesByJobNoAsync(string jobNo);
        Task<Result<(byte[] Data, string ContentType)>> GetWashCareImageFileAsync(string fileName);
    }
}
