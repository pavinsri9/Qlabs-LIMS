using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;

namespace Testing_Module.Services.Interface
{
    public interface ISampleDetailsService
    {
        Task<Result<List<SampleDetailItemDto>>> GetByReportIdAsync(int reportId);
        Task<Result<List<SampleDetailItemDto>>> BulkSaveAsync(int reportId, BulkSaveSampleDetailsRequestDto dto, int userBioId);
        Task<Result> DeleteAsync(int reportId, int sampleDetailId, int userBioId);
    }
}

