using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Models.Entity;

namespace Testing_Module.Repositories.Interface
{
    public interface ISampleDetailsRepository
    {
        Task<List<SampleDetails>> GetByReportIdAsync(int reportId);
        Task<Result<List<SampleDetailItemDto>>> BulkSaveAsync(int reportId, List<SaveSampleDetailItemDto> items, int userBioId);
        Task<Result> DeleteAsync(int reportId, int sampleDetailId, int userBioId);
    }
}

