using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.FeatureDto;

namespace Qlabs.Services.Interface
{
    public interface IFeatureService
    {
        Task<Result<FeatureDto>> CreateAsync(CreateFeatureDto dto, int userBioId);
        Task<Result<FeatureDto>> GetByIdAsync(int id);
        Task<Result<IEnumerable<FeatureDto>>> GetAllAsync(FeatureFilterDto? filter = null);
        Task<Result<List<FeatureTreeDto>>> GetFeatureTreeAsync();
        Task<Result<FeatureDto>> UpdateAsync(int id, UpdateFeatureDto dto, int userBioId);
        Task<Result> DeleteAsync(int id, int userBioId);
        Task<Result<List<FeatureTreeDto>>> GetMyMenuAsync(int roleId);
        Task<Result> ReorderFeaturesAsync(List<ReorderFeatureDto> items, int userBioId);
    }
}
