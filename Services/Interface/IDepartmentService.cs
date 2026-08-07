using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IInternalAPIService
    {
        Task<Result<List<DepartmentDto>>> GetDepartmentsAsync();
        Task<Result<JobNumberDto>> GetJobNumberAsync(string jobNumber);
        Task<Result<List<BatchNoDto>>> GetBatchNoAsync();
    }
}
