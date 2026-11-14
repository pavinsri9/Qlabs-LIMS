using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Testing_Module.Models.DTOs.TestReportDto;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Interface;

namespace Testing_Module.Services.Implementation
{
    public class SampleDetailsService : ISampleDetailsService
    {
        private readonly ISampleDetailsRepository _repository;

        public SampleDetailsService(ISampleDetailsRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<SampleDetailItemDto>>> GetByReportIdAsync(int reportId)
        {
            var details = await _repository.GetByReportIdAsync(reportId);
            var dtos = details.Select(sd => new SampleDetailItemDto(
                sd.Id,
                sd.SampleFieldId,
                sd.SampleField != null ? sd.SampleField.FieldName : string.Empty,
                sd.SampleField != null ? (int)sd.SampleField.Type : 2,
                sd.SampleField != null ? sd.SampleField.ApiFieldKey : null,
                sd.Value,
                sd.DisplayOrder
            )).ToList();

            return Result.Ok(dtos);
        }

        public async Task<Result<List<SampleDetailItemDto>>> BulkSaveAsync(int reportId, BulkSaveSampleDetailsRequestDto dto, int userBioId)
        {
            if (dto.Items == null)
            {
                return Result.Fail<List<SampleDetailItemDto>>("Sample details items cannot be null.");
            }

            return await _repository.BulkSaveAsync(reportId, dto.Items, userBioId);
        }

        public async Task<Result> DeleteAsync(int reportId, int sampleDetailId, int userBioId)
        {
            return await _repository.DeleteAsync(reportId, sampleDetailId, userBioId);
        }
    }
}

